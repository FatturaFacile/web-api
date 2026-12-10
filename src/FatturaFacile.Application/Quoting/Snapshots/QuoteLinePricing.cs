// <copyright file="QuoteLinePricing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Snapshots;

/// <summary>
/// The price of one line of a quote for a selection of the customer.
/// </summary>
/// <param name="Included">Whether the line is in the offer.</param>
/// <param name="UnitPrice">The unit price after the volume tiers; <see langword="null"/> for a line without price.</param>
/// <param name="ListTotal">The quantity times the unit price.</param>
/// <param name="Discount">The discount of the line, its section and the quote.</param>
/// <param name="Net">The net amount.</param>
/// <param name="TaxRate">The VAT rate.</param>
/// <param name="RunningSubtotal">For a subtotal line, the net total of its section up to the line.</param>
public sealed record QuoteLinePricing(bool Included, decimal? UnitPrice, decimal ListTotal, decimal Discount, decimal Net, decimal? TaxRate, decimal? RunningSubtotal = null);
