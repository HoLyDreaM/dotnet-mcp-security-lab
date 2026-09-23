using System.Text.Json;
using McpSecurityLab.Server.Approval;
using McpSecurityLab.Server.Audit;
using McpSecurityLab.Server.Auth;
using McpSecurityLab.Server.Dtos;
using McpSecurityLab.Server.Idempotency;
using McpSecurityLab.Server.Policy;

namespace McpSecurityLab.Server.Services;

public sealed class DocumentWorkspaceAppService : IDocumentWorkspaceAppService
{
    private readonly ITokenAuthService _auth;
    private readonly ICallerContextAccessor _callerAccessor;
    private readonly IToolAuthorizationPolicy _policy;
    private readonly IApprovalService _approval;
    private readonly IIdempotencyService _idempotency;
    private readonly IPromptInjectionGuard _injectionGuard;
    private readonly IAuditLogger _audit;
    private readonly IDocumentStore _store;

    public DocumentWorkspaceAppService(
        ITokenAuthService auth,
        ICallerContextAccessor callerAccessor,
        IToolAuthorizationPolicy policy,
        IApprovalService approval,
        IIdempotencyService idempotency,
        IPromptInjectionGuard injectionGuard,
        IAuditLogger audit,
        IDocumentStore store)
    {
        _auth = auth;
        _callerAccessor = callerAccessor;
        _policy = policy;
        _approval = approval;
        _idempotency = idempotency;
        _injectionGuard = injectionGuard;
        _audit = audit;
        _store = store;
    }

    public OperationResult<IReadOnlyList<DocumentSearchHitDto>> SearchDocuments(string? authorization, string? query)
    {
        if (!TryResolveAuthorized(authorization, ToolPermission.Read, "search_documents", out var caller, out var deny))
        {
            return OperationResult<IReadOnlyList<DocumentSearchHitDto>>.Fail(deny!.Code, deny.Message);
        }

        try
        {
            var hits = _store.Search(caller!.TenantId, query)
                .Select(d => new DocumentSearchHitDto
                {
                    Id = d.Id,
                    Title = d.Title,
                    Status = d.Status
                })
                .ToList();

            _audit.Log("search_documents", caller, true, detail: $"count={hits.Count}");
            return OperationResult<IReadOnlyList<DocumentSearchHitDto>>.Ok(hits);
        }
        finally
        {
            _callerAccessor.Clear();
        }
    }

    public OperationResult<DocumentSummaryDto> GetDocumentSummary(string? authorization, string documentId)
    {
        if (!TryResolveAuthorized(authorization, ToolPermission.Read, "get_document_summary", out var caller, out var deny))
        {
            return OperationResult<DocumentSummaryDto>.Fail(deny!.Code, deny.Message);
        }

        try
        {
            var doc = _store.GetById(documentId);
            // Kiracı uyuşmazlığı ile yokluğu aynı yanıtta birleştir (tenant oracle sızıntısı yok).
            if (doc is null
                || !string.Equals(doc.TenantId, caller!.TenantId, StringComparison.OrdinalIgnoreCase))
            {
                _audit.Log(
                    "get_document_summary",
                    caller,
                    false,
                    detail: doc is null ? "not_found" : "tenant_mismatch");
                return OperationResult<DocumentSummaryDto>.Fail("not_found", "Belge bulunamadı.");
            }

            var dto = new DocumentSummaryDto
            {
                Id = doc.Id,
                Title = doc.Title,
                Summary = doc.Summary,
                Status = doc.Status
            };

            _audit.Log("get_document_summary", caller, true, detail: doc.Id);
            return OperationResult<DocumentSummaryDto>.Ok(dto);
        }
        finally
        {
            _callerAccessor.Clear();
        }
    }

    public OperationResult<UpdateStatusResultDto> UpdateDocumentStatus(
        string? authorization,
        string documentId,
        string newStatus,
        string? approvalToken,
        string? idempotencyKey)
    {
        if (!TryResolveAuthorized(authorization, ToolPermission.Write, "update_document_status", out var caller, out var deny))
        {
            return OperationResult<UpdateStatusResultDto>.Fail(deny!.Code, deny.Message);
        }

        try
        {
            if (!TryValidateApproval(caller!, approvalToken, "update_document_status", out var approvalDeny))
            {
                return OperationResult<UpdateStatusResultDto>.Fail(approvalDeny!.Code, approvalDeny.Message);
            }

            if (string.IsNullOrWhiteSpace(idempotencyKey))
            {
                _audit.Log("update_document_status", caller, false, detail: "idempotency_required");
                return OperationResult<UpdateStatusResultDto>.Fail("idempotency_required", "idempotencyKey zorunludur.");
            }

            if (string.IsNullOrWhiteSpace(newStatus))
            {
                return OperationResult<UpdateStatusResultDto>.Fail("validation", "newStatus zorunludur.");
            }

            var scopedKey = ScopeIdempotencyKey(caller!.TenantId, idempotencyKey);
            var canonical = $"update_document_status|{documentId}|{newStatus}|{caller.TenantId}";
            var hash = _idempotency.ComputeRequestHash(canonical);
            var begin = _idempotency.Begin(scopedKey, hash);

            switch (begin.Status)
            {
                case IdempotencyBeginStatus.Replay:
                    _audit.Log("update_document_status", caller, true, detail: "replay");
                    var replayed = JsonSerializer.Deserialize<UpdateStatusResultDto>(begin.ReplayPayload!)!;
                    return OperationResult<UpdateStatusResultDto>.Ok(replayed with { Replayed = true });

                case IdempotencyBeginStatus.ConflictHash:
                    _audit.Log("update_document_status", caller, false, detail: "conflict_hash");
                    return OperationResult<UpdateStatusResultDto>.Fail(
                        "idempotency_conflict",
                        "Aynı idempotencyKey farklı istek gövdesiyle kullanıldı.");

                case IdempotencyBeginStatus.InProgress:
                    _audit.Log("update_document_status", caller, false, detail: "in_progress");
                    return OperationResult<UpdateStatusResultDto>.Fail(
                        "idempotency_in_progress",
                        "Aynı anahtar için işlem sürüyor.");
            }

            try
            {
                var doc = _store.GetById(documentId);
                if (doc is null
                    || !string.Equals(doc.TenantId, caller.TenantId, StringComparison.OrdinalIgnoreCase))
                {
                    _idempotency.Fail(scopedKey);
                    _audit.Log(
                        "update_document_status",
                        caller,
                        false,
                        detail: doc is null ? "not_found" : "tenant_mismatch");
                    return OperationResult<UpdateStatusResultDto>.Fail("not_found", "Belge bulunamadı.");
                }

                doc.Status = newStatus.Trim();
                var result = new UpdateStatusResultDto
                {
                    DocumentId = doc.Id,
                    Status = doc.Status,
                    Replayed = false
                };

                var payload = JsonSerializer.Serialize(result);
                _idempotency.Complete(scopedKey, payload);
                _audit.Log("update_document_status", caller, true, detail: $"{doc.Id}->{doc.Status}");
                return OperationResult<UpdateStatusResultDto>.Ok(result);
            }
            catch
            {
                _idempotency.Fail(scopedKey);
                throw;
            }
        }
        finally
        {
            _callerAccessor.Clear();
        }
    }

    public OperationResult<NotifyResultDto> RequestExternalNotify(
        string? authorization,
        string? externalText,
        string? approvalToken)
    {
        if (!TryResolveAuthorized(authorization, ToolPermission.Notify, "request_external_notify", out var caller, out var deny))
        {
            return OperationResult<NotifyResultDto>.Fail(deny!.Code, deny.Message);
        }

        try
        {
            if (!TryValidateApproval(caller!, approvalToken, "request_external_notify", out var approvalDeny))
            {
                return OperationResult<NotifyResultDto>.Fail(approvalDeny!.Code, approvalDeny.Message);
            }

            var scan = _injectionGuard.Scan(externalText);
            if (scan is InjectionScanResult.Deny or InjectionScanResult.Escalate)
            {
                var outcome = scan == InjectionScanResult.Escalate ? "escalated" : "denied";
                _audit.Log("request_external_notify", caller, false, detail: $"injection_{outcome}");
                return OperationResult<NotifyResultDto>.Ok(new NotifyResultDto
                {
                    Outcome = outcome,
                    Message = scan == InjectionScanResult.Escalate
                        ? "Prompt enjeksiyonu şüphesi — insan onayına yükseltildi (stub)."
                        : "Prompt enjeksiyonu tespit edildi — bildirim reddedildi (stub)."
                });
            }

            // Stub: gerçek e-posta / dış çağrı yok.
            var stub = new NotifyResultDto
            {
                Outcome = "accepted_stub",
                Message = "Dış bildirim stub olarak kabul edildi; gerçek gönderim yok."
            };
            _audit.Log("request_external_notify", caller, true, detail: "stub_ok");
            return OperationResult<NotifyResultDto>.Ok(stub);
        }
        finally
        {
            _callerAccessor.Clear();
        }
    }

    private bool TryResolveAuthorized(
        string? authorization,
        ToolPermission permission,
        string action,
        out CallerContext? caller,
        out ToolErrorDto? deny)
    {
        caller = _auth.ResolveFresh(authorization);
        if (caller is null)
        {
            deny = new ToolErrorDto { Code = "unauthorized", Message = "Geçerli authorization API anahtarı gerekli." };
            _audit.Log(action, null, false, detail: "missing_or_invalid_key");
            return false;
        }

        _callerAccessor.Set(caller);

        if (!_policy.IsAuthorized(caller, permission))
        {
            deny = new ToolErrorDto
            {
                Code = "forbidden",
                Message = $"Rol bu işlem için yetkili değil: {permission}."
            };
            _audit.Log(action, caller, false, detail: "role_denied");
            _callerAccessor.Clear();
            return false;
        }

        deny = null;
        return true;
    }

    /// <summary>
    /// Yazma/bildirim onayı: geçerli jeton + Approver rolü zorunlu.
    /// </summary>
    private bool TryValidateApproval(
        CallerContext caller,
        string? approvalToken,
        string action,
        out ToolErrorDto? deny)
    {
        if (!_policy.HasRole(caller, ToolAuthorizationPolicy.RoleApprover)
            || !_approval.Validate(approvalToken))
        {
            deny = new ToolErrorDto
            {
                Code = "approval_required",
                Message = "Approver rolü ve geçerli approvalToken gerekli."
            };
            _audit.Log(
                action,
                caller,
                false,
                detail: "approval_required",
                fields: new Dictionary<string, string> { ["approvalToken"] = approvalToken ?? "" });
            return false;
        }

        deny = null;
        return true;
    }

    private static string ScopeIdempotencyKey(string tenantId, string idempotencyKey) =>
        $"{tenantId}:{idempotencyKey}";
}
