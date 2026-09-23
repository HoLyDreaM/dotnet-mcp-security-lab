using System.Collections.Concurrent;
using McpSecurityLab.Server.Domain;

namespace McpSecurityLab.Server.Services;

public sealed class InMemoryDocumentStore : IDocumentStore
{
    private readonly ConcurrentDictionary<string, Document> _documents;

    public InMemoryDocumentStore()
    {
        var seed = new[]
        {
            new Document
            {
                Id = "doc-a-1",
                TenantId = "tenant-a",
                Title = "Onboarding Checklist",
                Summary = "Yeni çalışan onboarding adımları.",
                Status = "Draft",
                BodyPreview = "Kimlik doğrulama, erişim, eğitim..."
            },
            new Document
            {
                Id = "doc-a-2",
                TenantId = "tenant-a",
                Title = "Security Policy Overview",
                Summary = "Kurumsal güvenlik politikası özeti.",
                Status = "Published",
                BodyPreview = "Parola, MFA, veri sınıflandırma..."
            },
            new Document
            {
                Id = "doc-b-1",
                TenantId = "tenant-b",
                Title = "Tenant B Roadmap",
                Summary = "B kiracısına özel yol haritası.",
                Status = "Draft",
                BodyPreview = "Q1 hedefleri..."
            },
            new Document
            {
                Id = "doc-b-2",
                TenantId = "tenant-b",
                Title = "Incident Playbook",
                Summary = "Olay müdahale oyun kitabı.",
                Status = "Published",
                BodyPreview = "Tespit, izolasyon, iletişim..."
            }
        };

        _documents = new ConcurrentDictionary<string, Document>(
            seed.ToDictionary(d => d.Id, StringComparer.OrdinalIgnoreCase),
            StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<Document> Search(string tenantId, string? query)
    {
        var q = query?.Trim() ?? string.Empty;
        return _documents.Values
            .Where(d => string.Equals(d.TenantId, tenantId, StringComparison.OrdinalIgnoreCase))
            .Where(d =>
                q.Length == 0
                || d.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
                || d.Summary.Contains(q, StringComparison.OrdinalIgnoreCase)
                || d.Status.Contains(q, StringComparison.OrdinalIgnoreCase))
            .OrderBy(d => d.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public Document? GetById(string documentId)
    {
        _documents.TryGetValue(documentId, out var doc);
        return doc;
    }
}
