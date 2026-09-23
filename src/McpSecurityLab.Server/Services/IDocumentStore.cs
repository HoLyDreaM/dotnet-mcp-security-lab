using McpSecurityLab.Server.Domain;

namespace McpSecurityLab.Server.Services;

public interface IDocumentStore
{
    IReadOnlyList<Document> Search(string tenantId, string? query);
    Document? GetById(string documentId);
}
