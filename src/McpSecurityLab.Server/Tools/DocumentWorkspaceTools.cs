using System.ComponentModel;
using McpSecurityLab.Server.Dtos;
using McpSecurityLab.Server.Services;
using ModelContextProtocol.Server;

namespace McpSecurityLab.Server.Tools;

/// <summary>
/// Sentetik Document Workspace MCP araçları.
/// Kimlik doğrulama: stdio demosu için araç parametresi <c>authorization</c> (API anahtarı).
/// </summary>
[McpServerToolType]
public sealed class DocumentWorkspaceTools
{
    private readonly IDocumentWorkspaceAppService _workspace;

    public DocumentWorkspaceTools(IDocumentWorkspaceAppService workspace)
    {
        _workspace = workspace;
    }

    [McpServerTool(
        Name = "search_documents",
        Title = "Belgeleri ara",
        ReadOnly = true,
        Destructive = false,
        Idempotent = true,
        OpenWorld = false)]
    [Description("Kiracıya ait belgelerde arama yapar. Reader ve üzeri. Minimized DTO döner.")]
    public object SearchDocuments(
        [Description("API anahtarı (authorization)")] string authorization,
        [Description("Arama metni (isteğe bağlı)")] string? query = null)
    {
        var result = _workspace.SearchDocuments(authorization, query);
        return result.Success ? (object)result.Value! : result.Error!;
    }

    [McpServerTool(
        Name = "get_document_summary",
        Title = "Belge özeti",
        ReadOnly = true,
        Destructive = false,
        Idempotent = true,
        OpenWorld = false)]
    [Description("Belge özetini döner; kiracı eşleşmesi zorunlu.")]
    public object GetDocumentSummary(
        [Description("API anahtarı (authorization)")] string authorization,
        [Description("Belge kimliği")] string documentId)
    {
        var result = _workspace.GetDocumentSummary(authorization, documentId);
        return result.Success ? (object)result.Value! : result.Error!;
    }

    [McpServerTool(
        Name = "update_document_status",
        Title = "Belge durumunu güncelle",
        ReadOnly = false,
        Destructive = false,
        Idempotent = true,
        OpenWorld = false)]
    [Description("Belge durumunu günceller. Editor+; approvalToken ve idempotencyKey zorunlu.")]
    public object UpdateDocumentStatus(
        [Description("API anahtarı (authorization)")] string authorization,
        [Description("Belge kimliği")] string documentId,
        [Description("Yeni durum")] string newStatus,
        [Description("Onay jetonu")] string approvalToken,
        [Description("Idempotency anahtarı")] string idempotencyKey)
    {
        var result = _workspace.UpdateDocumentStatus(
            authorization, documentId, newStatus, approvalToken, idempotencyKey);
        return result.Success ? (object)result.Value! : result.Error!;
    }

    [McpServerTool(
        Name = "request_external_notify",
        Title = "Dış bildirim iste (stub)",
        ReadOnly = false,
        Destructive = false,
        Idempotent = false,
        OpenWorld = true)]
    [Description("Dış bildirim stub'ı. Onay zorunlu; externalText prompt enjeksiyon taramasından geçer. Gerçek e-posta yok.")]
    public object RequestExternalNotify(
        [Description("API anahtarı (authorization)")] string authorization,
        [Description("Dış metin / bildirim içeriği")] string externalText,
        [Description("Onay jetonu")] string approvalToken)
    {
        var result = _workspace.RequestExternalNotify(authorization, externalText, approvalToken);
        return result.Success ? (object)result.Value! : result.Error!;
    }
}
