// <copyright file="MarginBlockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.PriceMargin;

/// <summary>The figures of one selling price.</summary>
/// <param name="Price">The net price.</param>
/// <param name="Profit">Price minus cost.</param>
/// <param name="MarkupPercent">Profit on cost; <see langword="null"/> without a cost.</param>
/// <param name="MarginPercent">Profit on price; <see langword="null"/> without a price.</param>
/// <param name="Vat">The VAT on the price.</param>
/// <param name="Gross">The price including VAT.</param>
public sealed record MarginBlockDto(decimal Price, decimal Profit, decimal? MarkupPercent, decimal? MarginPercent, decimal Vat, decimal Gross);
