// <copyright file="CpqQuoteTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// The totals of a quote revision, with two decimals.
/// </summary>
/// <param name="Net">The net total.</param>
/// <param name="Tax">The tax total.</param>
/// <param name="Gross">The payable total.</param>
/// <param name="Cost">The cost.</param>
/// <param name="MarginPercent">The margin in percent of the net total.</param>
public sealed record CpqQuoteTotalsDto(string Net, string Tax, string Gross, string Cost, string? MarginPercent);
