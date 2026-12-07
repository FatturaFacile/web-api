// <copyright file="ConsolidationAcquisitionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// An acquisition as the API returns it (Laravel "ConsolidationInputResource" of a "ConsolidationAcquisition" with its fair value
/// adjustments and impairments).
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="GroupId">The group.</param>
/// <param name="MemberTenantId">The acquired member.</param>
/// <param name="AcquisitionDate">The date of the acquisition, as yyyy-MM-dd.</param>
/// <param name="Cost">The cost with four decimals, if known.</param>
/// <param name="NetAssetsAtAcquisition">The net assets at the date, with four decimals.</param>
/// <param name="AcquiredPercentage">The share acquired with four decimals, if known.</param>
/// <param name="RecogniseDeferredTax">Whether deferred taxes are recognised.</param>
/// <param name="DeferredTaxRate">The rate of the deferred taxes with four decimals, if any.</param>
/// <param name="InputCurrency">The currency of the amounts, if not the group currency.</param>
/// <param name="ExpectedFutureCharges">The future charges provided for, with four decimals, if any.</param>
/// <param name="ProvisionReleaseYears">The years of the release of the provision.</param>
/// <param name="FairValueAdjustments">The fair value adjustments.</param>
/// <param name="Impairments">The goodwill impairments by fiscal year.</param>
public sealed record ConsolidationAcquisitionDto(
    Guid Id,
    Guid GroupId,
    Guid MemberTenantId,
    string AcquisitionDate,
    string? Cost,
    string NetAssetsAtAcquisition,
    string? AcquiredPercentage,
    bool RecogniseDeferredTax,
    string? DeferredTaxRate,
    string? InputCurrency,
    string? ExpectedFutureCharges,
    int? ProvisionReleaseYears,
    IReadOnlyList<ConsolidationFairValueAdjustmentDto> FairValueAdjustments,
    IReadOnlyList<ConsolidationImpairmentDto> Impairments)
{
    /// <summary>
    /// Builds the DTO of an acquisition.
    /// </summary>
    /// <param name="acquisition">The acquisition.</param>
    /// <param name="adjustments">The fair value adjustments.</param>
    /// <param name="impairments">The impairments.</param>
    /// <returns>The DTO.</returns>
    public static ConsolidationAcquisitionDto From(
        ConsolidationAcquisition acquisition,
        IEnumerable<ConsolidationFairValueAdjustment> adjustments,
        IEnumerable<ConsolidationGoodwillImpairment> impairments)
    {
        ArgumentNullException.ThrowIfNull(acquisition);
        ArgumentNullException.ThrowIfNull(adjustments);
        ArgumentNullException.ThrowIfNull(impairments);
        return new ConsolidationAcquisitionDto(
            acquisition.Id,
            acquisition.GroupId,
            acquisition.MemberTenantId,
            LedgerDateFormat.Day(acquisition.AcquisitionDate),
            Text(acquisition.Cost),
            AccrualAmounts.Text4(acquisition.NetAssetsAtAcquisition),
            Text(acquisition.AcquiredPercentage),
            acquisition.RecogniseDeferredTax,
            Text(acquisition.DeferredTaxRate),
            acquisition.InputCurrency,
            Text(acquisition.ExpectedFutureCharges),
            acquisition.ProvisionReleaseYears,
            [.. adjustments.Select(ConsolidationFairValueAdjustmentDto.From)],
            [.. impairments.Select(ConsolidationImpairmentDto.From)]);
    }

    private static string? Text(decimal? value) => value is { } amount ? AccrualAmounts.Text4(amount) : null;
}
