// <copyright file="UncertifiedSalSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals.SelfBilling;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Infrastructure.SupplierPortals;

/// <summary>
/// The statements while the construction trades module, which certifies them, is not part of the system: there are none,
/// so a SAL agreement has nothing to bill.
/// </summary>
public sealed class UncertifiedSalSource : ISelfBillingSalSource
{
    /// <inheritdoc />
    public Task<IReadOnlyList<SelfBillingSourceItem>> ListAsync(SelfBillingAgreement agreement, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<SelfBillingSourceItem>>([]);
}
