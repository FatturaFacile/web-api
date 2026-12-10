// <copyright file="MarginSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.Margin;

/// <summary>
/// The worst verdict over the lines of a document and the margin that caused it.
/// </summary>
/// <param name="Status">The worst verdict (see <see cref="MarginStatuses"/>).</param>
/// <param name="MarginPercent">The lowest margin among the lines with that verdict.</param>
/// <param name="ThresholdPercent">The minimum margin of that line's policy.</param>
public sealed record MarginSummary(string Status, decimal? MarginPercent, decimal? ThresholdPercent);
