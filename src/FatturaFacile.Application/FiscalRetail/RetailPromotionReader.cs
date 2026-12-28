// <copyright file="RetailPromotionReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Reads the promotions running now.</summary>
/// <param name="promotions">The promotions.</param>
/// <param name="clock">The clock of the company.</param>
public sealed class RetailPromotionReader(IRepository<RetailPromotion> promotions, RetailClock clock)
{
    /// <summary>Gets the promotions running now.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The promotions.</returns>
    public Task<IReadOnlyList<RetailPromotion>> RunningAsync(CancellationToken cancellationToken) => RunningAsync(moment: null, cancellationToken);

    /// <summary>Gets the promotions that ran at a moment.</summary>
    /// <param name="moment">The moment of the sale, or <see langword="null"/> for now.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The promotions.</returns>
    public async Task<IReadOnlyList<RetailPromotion>> RunningAsync(DateTimeOffset? moment, CancellationToken cancellationToken)
    {
        var (utc, local) = await clock.AtAsync(moment, cancellationToken).ConfigureAwait(false);
        var found = await promotions.ListAsync(p => p.IsActive, cancellationToken).ConfigureAwait(false);
        return [.. found.Where(p => RetailPromotionEngine.IsActiveAt(p, utc, local))];
    }
}
