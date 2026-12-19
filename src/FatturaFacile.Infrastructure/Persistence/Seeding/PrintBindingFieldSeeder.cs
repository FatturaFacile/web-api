// <copyright file="PrintBindingFieldSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the standard (global) data-binding fields of the print designer, one row per path and document type. Running it again updates the rows by
/// their document type and path and leaves the calculated fields of the companies untouched.
/// </summary>
/// <param name="context">The context.</param>
public sealed class PrintBindingFieldSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 85;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<TemplateDataBindingField>()
            .IgnoreQueryFilters()
            .Where(f => f.TenantId == null && f.DeletedAt == null)
            .ToDictionaryAsync(f => f.DocumentType + "|" + f.FieldPath, StringComparer.Ordinal, cancellationToken)
            .ConfigureAwait(false);

        foreach (var definition in PrintBindingCatalog.Definitions)
        {
            foreach (var type in definition.Documents)
            {
                var path = "{{" + definition.Path + "}}";
                if (!existing.TryGetValue(type + "|" + path, out var field))
                {
                    field = new TemplateDataBindingField { DocumentType = type, FieldPath = path };
                    _ = context.Set<TemplateDataBindingField>().Add(field);
                }

                field.Category = definition.Category;
                field.TranslationKey = PrintBindingCatalog.TranslationKey(definition.Path);
                field.DataType = definition.DataType;
                field.IsSystem = true;
            }
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
