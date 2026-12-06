// <copyright file="SupplierAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Loads the suppliers the procurement handlers work on and enforces the supplier policy (Laravel "SupplierPolicy"): a supplier
/// of another tenant or company does not exist, and a locked supplier cannot be changed or deleted. Shared by every procurement
/// slice that works on one supplier.
/// </summary>
/// <param name="suppliers">The suppliers (tenant and company scoped).</param>
/// <param name="categories">The supplier categories.</param>
public sealed class SupplierAccess(IRepository<Supplier> suppliers, IRepository<SupplierCategory> categories)
{
    /// <summary>
    /// Loads a supplier for change.
    /// </summary>
    /// <param name="id">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked supplier.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The supplier does not exist.</exception>
    public Task<Supplier> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>
    /// Loads a supplier that is not locked, for a change or a deletion.
    /// </summary>
    /// <param name="id">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked supplier.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The supplier does not exist.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The supplier is locked.</exception>
    public Task<Supplier> RequireEditableAsync(Guid id, CancellationToken cancellationToken) => RequireEditableCoreAsync(id, cancellationToken);

    /// <summary>
    /// Loads the category of a supplier.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The category, or <see langword="null"/> when the supplier has none.</returns>
    public Task<SupplierCategory?> CategoryOfAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return supplier.SupplierCategoryId is { } id ? categories.GetByIdAsync(id, cancellationToken) : Task.FromResult<SupplierCategory?>(null);
    }

    /// <summary>
    /// Maps a supplier with its category to the response contract.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response record.</returns>
    public Task<SupplierDto> PresentAsync(Supplier supplier, CancellationToken cancellationToken) => PresentCoreAsync(supplier, cancellationToken);

    private async Task<SupplierDto> PresentCoreAsync(Supplier supplier, CancellationToken cancellationToken) =>
        SupplierPresenter.Map(supplier, await CategoryOfAsync(supplier, cancellationToken).ConfigureAwait(false));

    private async Task<Supplier> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await suppliers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ProcurementErrors.SupplierMissing();

    private async Task<Supplier> RequireEditableCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var supplier = await RequireCoreAsync(id, cancellationToken).ConfigureAwait(false);
        return supplier.IsLocked ? throw ProcurementErrors.SupplierIsLocked() : supplier;
    }
}
