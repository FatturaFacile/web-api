// <copyright file="ISelfBillingSalSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>
/// The work progress statements (SAL) certified for a supplier or subcontractor. The construction trades module provides
/// them: each item is one certified statement with quantity 1, the certified amount as unit price and the VAT of the
/// agreement. Claimed statements are excluded by the caller.
/// </summary>
public interface ISelfBillingSalSource
{
    /// <summary>The certified statements of the supplier of an agreement.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statements.</returns>
    public Task<IReadOnlyList<SelfBillingSourceItem>> ListAsync(SelfBillingAgreement agreement, CancellationToken cancellationToken);
}
