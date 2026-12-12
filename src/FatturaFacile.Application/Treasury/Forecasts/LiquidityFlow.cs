// <copyright file="LiquidityFlow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// An expected cash flow of the forecast horizon, before any scenario.
/// </summary>
/// <param name="Date">The day the flow is expected on.</param>
/// <param name="Direction">The direction: inflow or outflow.</param>
/// <param name="Source">The source: receivable, payable or recurring.</param>
/// <param name="Reference">The invoice number or the name of the recurring item.</param>
/// <param name="Amount">The amount.</param>
public sealed record LiquidityFlow(DateOnly Date, string Direction, string Source, string Reference, decimal Amount);
