// <copyright file="EfSupplierDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Procurement;

/// <summary>
/// Looks suppliers up across the whole tenant, including the deleted ones: the tenant filter stays on, the company and the
/// soft-delete filters are lifted (a deleted supplier still holds its code and its contact, whatever its company).
/// </summary>
/// <param name="context">The database context.</param>
public sealed class EfSupplierDirectory(ApplicationDbContext context) : ISupplierDirectory
{
    /// <inheritdoc/>
    public Task<bool> CodeExistsAsync(string supplierCode, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplierCode);
        return Suppliers().AnyAsync(s => s.SupplierCode == supplierCode, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> IsRegisteredAsync(Guid contactId, CancellationToken cancellationToken) =>
        Suppliers().AnyAsync(s => s.Id == contactId, cancellationToken);

    private IQueryable<Supplier> Suppliers() =>
        context.Set<Supplier>().IgnoreQueryFilters([QueryFilterNames.Company, QueryFilterNames.SoftDelete]);
}
