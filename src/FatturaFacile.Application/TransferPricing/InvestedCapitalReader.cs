// <copyright file="InvestedCapitalReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResponsibilityCenters;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>
/// The invested capital behind an agreement: that of the active responsibility centers of the provider that are linked to the
/// shared cost centers of the agreement and keep their books in its currency.
/// </summary>
/// <param name="centers">The responsibility centers.</param>
public sealed class InvestedCapitalReader(IRepository<ResponsibilityCenter> centers)
{
    /// <summary>Gets the capital of each agreement.</summary>
    /// <param name="agreements">The agreements.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The capital by agreement; zero without linked centers.</returns>
    public Task<IReadOnlyDictionary<Guid, decimal>> ByAgreementAsync(IReadOnlyList<TransferPricingAgreement> agreements, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreements);
        return ReadAsync(agreements, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, decimal>> ReadAsync(IReadOnlyList<TransferPricingAgreement> agreements, CancellationToken cancellationToken)
    {
        var holders = await centers.ListAsync(
            c => c.IsActive && c.AnalyticalCostCenterId != null && c.InvestedCapital > 0m, cancellationToken).ConfigureAwait(false);
        return agreements.ToDictionary(a => a.Id, a => holders
            .Where(c => string.Equals(c.Currency, a.Currency, StringComparison.Ordinal)
                && (a.SharedCostCenterIds?.Contains(c.AnalyticalCostCenterId!.Value) ?? false))
            .Sum(c => c.InvestedCapital));
    }
}
