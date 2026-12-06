// <copyright file="DeferredChartAccountLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.CostRules;

namespace FatturaFacile.Infrastructure.Purchases;

/// <summary>
/// Stand-in until the chart of accounts is ported: every non-empty identifier is accepted.
/// </summary>
public sealed class DeferredChartAccountLookup : IChartAccountLookup
{
    /// <inheritdoc/>
    public Task<bool> ExistsAsync(Guid accountId, CancellationToken cancellationToken) =>
        Task.FromResult(accountId != Guid.Empty);
}
