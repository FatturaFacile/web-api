// <copyright file="PriceIndexRatePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RecurringContracts;

namespace FatturaFacile.Application.RecurringContracts.PriceIndices;

/// <summary>
/// Builds the view of a price index rate.
/// </summary>
public static class PriceIndexRatePresenter
{
    /// <summary>Builds the view.</summary>
    /// <param name="rate">The rate.</param>
    /// <returns>The view.</returns>
    public static PriceIndexRateDto Present(PriceIndexRate rate)
    {
        ArgumentNullException.ThrowIfNull(rate);
        return new PriceIndexRateDto(
            rate.Id,
            rate.TenantId,
            rate.IndexType,
            rate.Period,
            ContractAmounts.Format4(rate.IndexValue),
            rate.PublishedAt,
            rate.SourceReference,
            rate.CreatedAt);
    }
}
