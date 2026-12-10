// <copyright file="SimulateQuoteMarginQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Simulates a discount and margin what-if on a quote, never saved; reserved to the roles that see costs.
/// </summary>
/// <param name="QuoteId">The quote.</param>
/// <param name="Mode">The mode: "discount_percent", "target_margin_percent" or "target_total_price".</param>
/// <param name="Value">The percentage (0 to 100) or, for "target_total_price", the price.</param>
/// <param name="SurchargeAmount">The surcharge on the quote, when any.</param>
/// <param name="SetupCost">The setup cost of the quote, when any.</param>
/// <param name="CostExchangeRate">The rate that converts the costs into the currency of the quote, when any.</param>
public sealed record SimulateQuoteMarginQuery(Guid QuoteId, string? Mode, decimal? Value, decimal? SurchargeAmount, decimal? SetupCost, decimal? CostExchangeRate)
    : IQuery<QuoteSimulationDto>;
