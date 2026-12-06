// <copyright file="SkontoTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// The cash-discount terms that apply to a supplier document: a percentage off when it is paid within a number of days of the
/// document date, the full amount within the net days.
/// </summary>
/// <param name="Percentage">The discount percentage.</param>
/// <param name="Days">The days within which the discount applies.</param>
/// <param name="NetDays">The net payment days, when known.</param>
/// <param name="Source">Where the terms come from (see <see cref="SkontoSources"/>).</param>
public sealed record SkontoTerms(decimal Percentage, int Days, int? NetDays, string Source)
{
    /// <summary>
    /// Gets a value indicating whether the terms can earn a discount: a percentage in (0, 100] and non-negative days.
    /// </summary>
    public bool IsUsable => Percentage is > 0m and <= 100m && Days >= 0;
}
