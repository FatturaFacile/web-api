// <copyright file="ManualItemsSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>
/// The manual forecast items of the CFO (Laravel "ManualItemsSource"): assumptions and flows no ledger holds yet, with the tier and
/// category they carry, expanded into their occurrences inside the horizon.
/// </summary>
/// <param name="items">The manual items.</param>
public sealed class ManualItemsSource(IRepository<ForecastManualItem> items) : IForecastFlowSource
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ForecastFlow>> FlowsAsync(FlowContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return FlowsCoreAsync(context, cancellationToken);
    }

    private async Task<IReadOnlyList<ForecastFlow>> FlowsCoreAsync(FlowContext context, CancellationToken cancellationToken)
    {
        var currency = context.Currency;
        var active = await items.ListAsync(i => i.IsActive && i.Currency == currency, cancellationToken).ConfigureAwait(false);
        return
        [
            .. active.SelectMany(item => item.OccurrencesBetween(context.Start, context.End).Select(date =>
                new ForecastFlow(date, item.Direction, item.Tier, item.Category, item.Label, LiquidityFormat.Round2(item.Amount)))),
        ];
    }
}
