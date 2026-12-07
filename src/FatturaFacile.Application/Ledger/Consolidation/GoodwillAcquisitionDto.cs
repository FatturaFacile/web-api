// <copyright file="GoodwillAcquisitionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The goodwill of one acquisition in the goodwill schedule of a run, amounts as text with four decimals in the group currency.
/// </summary>
/// <param name="AcquisitionId">The acquisition.</param>
/// <param name="MemberTenantId">The acquired member.</param>
/// <param name="AcquisitionDate">The date of the acquisition, as yyyy-MM-dd.</param>
/// <param name="Cost">The cost of the acquisition.</param>
/// <param name="FairNetAssets">The net assets at fair value.</param>
/// <param name="AcquiredShare">The acquired share of the fair net assets.</param>
/// <param name="Goodwill">The goodwill at acquisition (negative for a negative goodwill).</param>
/// <param name="Schedule">The fiscal years of a positive goodwill.</param>
public sealed record GoodwillAcquisitionDto(
    Guid AcquisitionId,
    Guid MemberTenantId,
    string AcquisitionDate,
    string Cost,
    string FairNetAssets,
    string AcquiredShare,
    string Goodwill,
    IReadOnlyList<GoodwillYearDto> Schedule)
{
    /// <summary>
    /// Builds the DTO of the goodwill of an acquisition.
    /// </summary>
    /// <param name="result">The goodwill.</param>
    /// <returns>The DTO.</returns>
    public static GoodwillAcquisitionDto From(GoodwillResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return new GoodwillAcquisitionDto(
            result.Acquisition.Id,
            result.Acquisition.MemberTenantId,
            LedgerDateFormat.Day(result.Acquisition.AcquisitionDate),
            ConsolidationNumbers.Text(result.Cost),
            ConsolidationNumbers.Text(result.FairNetAssets),
            ConsolidationNumbers.Text(result.AcquiredShare),
            ConsolidationNumbers.Text(result.Goodwill),
            [.. result.Schedule.Select(GoodwillYearDto.From)]);
    }
}
