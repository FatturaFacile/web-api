// <copyright file="GoodwillResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The goodwill of one acquisition: the amount at acquisition (negative for a negative goodwill) and, for a positive goodwill, the
/// schedule of its amortisation and impairments up to the period.
/// </summary>
/// <param name="Acquisition">The acquisition.</param>
/// <param name="FairNetAssets">The net assets of the member at fair value, in the group currency.</param>
/// <param name="AcquiredShare">The share of the fair net assets that was acquired, in the group currency.</param>
/// <param name="Cost">The cost of the acquisition, in the group currency.</param>
/// <param name="Goodwill">The goodwill: the cost less the acquired share (negative for a negative goodwill).</param>
/// <param name="Schedule">The fiscal years from the year of the acquisition to the year of the period; empty without a positive goodwill.</param>
public sealed record GoodwillResult(
    ConsolidationAcquisition Acquisition,
    decimal FairNetAssets,
    decimal AcquiredShare,
    decimal Cost,
    decimal Goodwill,
    IReadOnlyList<GoodwillScheduleRow> Schedule)
{
    /// <summary>
    /// Gets the amortisation of the year of the period (the last row of the schedule).
    /// </summary>
    public decimal CurrentAmortisation => Schedule.Count == 0 ? 0m : Schedule[^1].Amortisation;

    /// <summary>
    /// Gets the impairment of the year of the period (the last row of the schedule).
    /// </summary>
    public decimal CurrentImpairment => Schedule.Count == 0 ? 0m : Schedule[^1].Impairment;

    /// <summary>
    /// Gets the amortisation of the years before the year of the period.
    /// </summary>
    public decimal PriorAmortisation => Schedule.Count == 0 ? 0m : Schedule.Take(Schedule.Count - 1).Sum(r => r.Amortisation);

    /// <summary>
    /// Gets the impairments of the years before the year of the period.
    /// </summary>
    public decimal PriorImpairment => Schedule.Count == 0 ? 0m : Schedule.Take(Schedule.Count - 1).Sum(r => r.Impairment);

    /// <summary>
    /// Gets the goodwill at the end of the period (the last row of the schedule), or 0 without a positive goodwill.
    /// </summary>
    public decimal Closing => Schedule.Count == 0 ? 0m : Schedule[^1].Closing;
}
