using McpSecurityLab.Server.Dtos;

namespace McpSecurityLab.Server.Services;

/// <summary>
/// Güvenlik boru hattını uygulayan uygulama servisi.
/// Araçlar ince kalır; testler bu arayüzü DI ile çağırır.
/// </summary>
public interface IDocumentWorkspaceAppService
{
    OperationResult<IReadOnlyList<DocumentSearchHitDto>> SearchDocuments(string? authorization, string? query);

    OperationResult<DocumentSummaryDto> GetDocumentSummary(string? authorization, string documentId);

    OperationResult<UpdateStatusResultDto> UpdateDocumentStatus(
        string? authorization,
        string documentId,
        string newStatus,
        string? approvalToken,
        string? idempotencyKey);

    OperationResult<NotifyResultDto> RequestExternalNotify(
        string? authorization,
        string? externalText,
        string? approvalToken);
}
