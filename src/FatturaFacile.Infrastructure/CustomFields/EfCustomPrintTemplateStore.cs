// <copyright file="EfCustomPrintTemplateStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomFields.Printing;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.CustomFields;

/// <summary>Reads the codes of the print templates, deleted ones included.</summary>
/// <param name="context">The database.</param>
public sealed class EfCustomPrintTemplateStore(ApplicationDbContext context) : ICustomPrintTemplateStore
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<string>> UsedCodesAsync(Guid? tenantId, string documentType, CancellationToken cancellationToken) =>
        await context.CustomPrintTemplates
            .IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            .Where(t => t.TenantId == tenantId && t.DocumentType == documentType)
            .Select(t => t.Code)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}
