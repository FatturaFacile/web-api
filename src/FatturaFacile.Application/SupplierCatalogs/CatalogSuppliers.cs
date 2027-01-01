// <copyright file="CatalogSuppliers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Checks and names the suppliers of the active company.</summary>
/// <param name="suppliers">The suppliers.</param>
public sealed class CatalogSuppliers(IRepository<Supplier> suppliers)
{
    /// <summary>Runs the require async operation.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the require async operation.</returns>
    /// <exception cref="Exceptions.RequestValidationException">No supplier of the tenant has the id.</exception>
    public async Task<Supplier> RequireAsync(Guid? id, CancellationToken cancellationToken) =>
        (id is { } value ? await suppliers.GetByIdAsync(value, cancellationToken).ConfigureAwait(false) : null)
        ?? throw CatalogErrors.Invalid("supplier_invalid", "supplier_id", "The selected supplier id is invalid.");

    /// <summary>Runs the names async operation.</summary>
    /// <param name="ids">The ids.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the names async operation.</returns>
    public async Task<IReadOnlyDictionary<Guid, string>> NamesAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.Distinct().ToList();
        var rows = await suppliers.ListAsync(s => wanted.Contains(s.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(s => s.Id, s => s.CompanyName);
    }
}
