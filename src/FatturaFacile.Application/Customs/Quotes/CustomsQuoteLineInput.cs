// <copyright file="CustomsQuoteLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>A line to quote.</summary>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The price of one unit.</param>
public sealed record CustomsQuoteLineInput(string? Description, decimal? Quantity, decimal? UnitPrice);
