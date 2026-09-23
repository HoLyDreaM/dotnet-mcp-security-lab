# Değişiklik Günlüğü

Tüm önemli değişiklikler bu dosyada tutulur.

## [1.0.0] — 2026-03-23

### Eklendi

- .NET 8 stdio MCP güvenlik laboratuvarı (`mcp-security-lab`)
- Sentetik Document Workspace (kiracı izolasyonu, bellek içi seed)
- Güvenlik boru hattı: CallerContext, rol yetkilendirme, onay, idempotency, prompt enjeksiyon tarama, denetim günlüğü (redaksiyon)
- Araçlar: `search_documents`, `get_document_summary`, `update_document_status`, `request_external_notify` (stub)
- xUnit testleri (yetkisiz erişim, kiracı, idempotency, enjeksiyon, mutlu yollar)
