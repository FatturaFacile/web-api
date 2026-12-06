// <copyright file="ToleranceBookLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Loads the tolerance rules and the company defaults into a <see cref="ToleranceBook"/>.
/// </summary>
/// <param name="rules">The tolerance rules (tenant scoped).</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="settings">The procurement settings.</param>
public sealed class ToleranceBookLoader(IRepository<InvoiceMatchToleranceRule> rules, IRepository<Supplier> suppliers, ProcurementSettingsService settings)
{
    /// <summary>
    /// Loads the book for the supplier of an order.
    /// </summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The book.</returns>
    public Task<ToleranceBook> LoadAsync(Guid? supplierId, CancellationToken cancellationToken) => LoadCoreAsync(supplierId, cancellationToken);

    private async Task<ToleranceBook> LoadCoreAsync(Guid? supplierId, CancellationToken cancellationToken)
    {
        var active = await rules.ListAsync(r => r.IsActive, cancellationToken).ConfigureAwait(false);
        var supplier = supplierId is { } id ? await suppliers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var price = await settings.PriceToleranceAsync(supplier, cancellationToken).ConfigureAwait(false);
        var company = await settings.ForTenantAsync(cancellationToken).ConfigureAwait(false);
        return new ToleranceBook(active, new MatchTolerance(price.Percent, price.Amount, company.OverReceiptTolerancePercent, 0m), supplierId);
    }
}
