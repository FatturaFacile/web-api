// <copyright file="CertifiedReplyTemplateSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.CertifiedMail;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the shared reply templates of the certified mail (Laravel "CertifiedMailReferenceSeeder") as rows without a
/// tenant, found by code and language and refreshed; company templates are never touched.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class CertifiedReplyTemplateSeeder(ApplicationDbContext context) : IDataSeeder
{
    private const string ResourceName = "FatturaFacile.Infrastructure.Seeding.certified-reply-templates.json";

    /// <inheritdoc/>
    public int Order => 95;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var stream = typeof(CertifiedReplyTemplateSeeder).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException("The certified reply templates resource is missing.");
        await using var disposal = stream.ConfigureAwait(false);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken).ConfigureAwait(false);
        var stored = await context.Set<CertifiedReplyTemplate>()
            .IgnoreQueryFilters()
            .Where(t => t.TenantId == null && t.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
#pragma warning disable IDISP004 // The enumerators hold nothing to release.
        foreach (var item in document.RootElement.EnumerateArray())
        {
            var code = Text(item, "code");
            foreach (var text in item.GetProperty("texts").EnumerateObject())
            {
                var template = stored.Find(t => string.Equals(t.Code, code, StringComparison.Ordinal) && string.Equals(t.Locale, text.Name, StringComparison.Ordinal));
                if (template is null)
                {
                    template = new CertifiedReplyTemplate { Code = code, Locale = text.Name };
                    _ = context.Set<CertifiedReplyTemplate>().Add(template);
                }

                template.Jurisdiction = Text(item, "jurisdiction");
                template.ApplicableCategories = item.GetProperty("categories").GetRawText();
                template.Name = Text(text.Value, "name");
                template.SubjectTemplate = Text(text.Value, "subject");
                template.BodyTemplate = Text(text.Value, "body");
                template.IsSystem = true;
                template.IsActive = true;
            }
        }
#pragma warning restore IDISP004

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static string Text(JsonElement element, string name) => element.GetProperty(name).GetString() ?? string.Empty;
}
