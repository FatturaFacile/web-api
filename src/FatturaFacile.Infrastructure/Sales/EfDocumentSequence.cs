// <copyright file="EfDocumentSequence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Sales;

/// <summary>
/// <see cref="IDocumentSequence"/> over the "document_sequences" table. The series row is created on first use with an
/// "INSERT ... ON CONFLICT DO NOTHING" (so concurrent first calls do not abort the transaction), then incremented with a
/// single "UPDATE" that locks the row until the transaction ends: numbers are handed out one at a time and never
/// skipped, and a rollback gives the number back.
/// </summary>
/// <param name="context">The context.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class EfDocumentSequence(ApplicationDbContext context, ITenantProvider tenants) : IDocumentSequence
{
    /// <inheritdoc/>
    public Task<DocumentNumber> NextAsync(string documentType, int fiscalYear, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentType);
        var tenantId = tenants.TenantId
            ?? throw new ForbiddenAccessException("tenant_context_required", "An active tenant is required to generate sequential document numbers.");
        return NextCoreAsync(tenantId, documentType, fiscalYear, cancellationToken);
    }

    private async Task<DocumentNumber> NextCoreAsync(Guid tenantId, string documentType, int fiscalYear, CancellationToken cancellationToken)
    {
        var id = Guid.CreateVersion7();
        var prefix = DocumentTypes.DefaultPrefix(documentType);
        _ = await context.Database.ExecuteSqlAsync(
            $"INSERT INTO document_sequences (id, tenant_id, document_type, fiscal_year, prefix, last_number, padding) VALUES ({id}, {tenantId}, {documentType}, {fiscalYear}, {prefix}, 0, {DocumentSequence.DefaultPadding}) ON CONFLICT (tenant_id, document_type, fiscal_year) DO NOTHING",
            cancellationToken).ConfigureAwait(false);

        var series = context.Set<DocumentSequence>()
            .IgnoreQueryFilters()
            .Where(s => s.TenantId == tenantId && s.DocumentType == documentType && s.FiscalYear == fiscalYear);
        _ = await series
            .ExecuteUpdateAsync(set => set.SetProperty(s => s.LastNumber, s => s.LastNumber + 1), cancellationToken)
            .ConfigureAwait(false);
        var row = await series
            .AsNoTracking()
            .Select(s => new { s.LastNumber, s.Prefix, s.Padding })
            .SingleAsync(cancellationToken)
            .ConfigureAwait(false);
        return new DocumentNumber(DocumentTypes.FormatNumber(row.Prefix, fiscalYear, row.LastNumber, row.Padding), row.LastNumber, fiscalYear);
    }
}
