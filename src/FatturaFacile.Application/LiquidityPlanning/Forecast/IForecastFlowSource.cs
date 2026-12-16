// <copyright file="IForecastFlowSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>
/// A source of expected cash flows of the forecast (a ledger, an order book, a contract register...). A source with no record
/// returns an empty list; it never fails because an optional module has nothing to report (Laravel "FlowSource").
/// </summary>
public interface IForecastFlowSource
{
    /// <summary>Reads the flows of the horizon.</summary>
    /// <param name="context">The currency, the window and the settings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The flows.</returns>
    public Task<IReadOnlyList<ForecastFlow>> FlowsAsync(FlowContext context, CancellationToken cancellationToken);
}
