// <copyright file="QuoteTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Snapshots;

/// <summary>
/// The totals of a quote.
/// </summary>
/// <param name="Net">The net total.</param>
/// <param name="Tax">The tax total.</param>
/// <param name="Gross">The total with tax, before the rounding.</param>
/// <param name="Rounding">The cash rounding.</param>
/// <param name="Payable">The total to pay.</param>
/// <param name="Cost">The cost.</param>
/// <param name="Margin">The margin in currency.</param>
/// <param name="MarginPercent">The margin in percent of the net total; <see langword="null"/> without net.</param>
public sealed record QuoteTotals(decimal Net, decimal Tax, decimal Gross, decimal Rounding, decimal Payable, decimal Cost, decimal Margin, decimal? MarginPercent);
