// <copyright file="SwissAnhangDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.SwissAnhang;

/// <summary>
/// The notes (Anhang) of the annual accounts of a fiscal year as the API returns them. A year without saved notes shows the defaults
/// with a null identifier.
/// </summary>
/// <param name="Id">The identifier; <see langword="null"/> before the notes are first saved.</param>
/// <param name="FiscalYearId">The fiscal year.</param>
/// <param name="FteBand">The band of full-time equivalents.</param>
/// <param name="ValuationPrinciples">The valuation principles.</param>
/// <param name="PledgedAssetsAmount">The pledged assets with four decimals.</param>
/// <param name="PledgedAssetsDetails">The details of the pledged assets.</param>
/// <param name="LeasingCommitmentsAmount">The leasing commitments with four decimals.</param>
/// <param name="LeasingCommitmentsDetails">The details of the leasing commitments.</param>
/// <param name="PensionFundLiabilitiesAmount">The pension fund liabilities with four decimals; <see langword="null"/> when there are none to report.</param>
/// <param name="PensionFundLiabilitiesDetails">The details of the pension fund liabilities.</param>
/// <param name="FireInsuranceValues">The fire insurance values (an array or an object).</param>
/// <param name="SubsequentEvents">The events after the balance sheet date.</param>
/// <param name="AuditorFeesAudit">The auditor fees for the audit with four decimals.</param>
/// <param name="AuditorFeesOther">The auditor fees for other services with four decimals.</param>
/// <param name="ExtraDisclosures">The other disclosures (an array or an object).</param>
/// <param name="UpdatedBy">The user who saved the notes last.</param>
/// <param name="UpdatedAt">The instant the notes were saved last.</param>
/// <param name="AvailableFteBands">The accepted bands of full-time equivalents.</param>
public sealed record SwissAnhangDto(
    Guid? Id,
    Guid FiscalYearId,
    string FteBand,
    string? ValuationPrinciples,
    string PledgedAssetsAmount,
    string? PledgedAssetsDetails,
    string LeasingCommitmentsAmount,
    string? LeasingCommitmentsDetails,
    string? PensionFundLiabilitiesAmount,
    string? PensionFundLiabilitiesDetails,
    JsonElement? FireInsuranceValues,
    string? SubsequentEvents,
    string AuditorFeesAudit,
    string AuditorFeesOther,
    JsonElement? ExtraDisclosures,
    Guid? UpdatedBy,
    string? UpdatedAt,
    IReadOnlyList<string> AvailableFteBands)
{
    /// <summary>
    /// Builds the DTO of saved notes.
    /// </summary>
    /// <param name="note">The notes.</param>
    /// <returns>The DTO.</returns>
    public static SwissAnhangDto From(SwissStatutoryNote note)
    {
        ArgumentNullException.ThrowIfNull(note);
        return new SwissAnhangDto(
            note.Id,
            note.FiscalYearId,
            note.FteBand,
            note.ValuationPrinciples,
            AccrualAmounts.Text4(note.PledgedAssetsAmount),
            note.PledgedAssetsDetails,
            AccrualAmounts.Text4(note.LeasingCommitmentsAmount),
            note.LeasingCommitmentsDetails,
            note.PensionFundLiabilitiesAmount is { } pension ? AccrualAmounts.Text4(pension) : null,
            note.PensionFundLiabilitiesDetails,
            Structure(note.FireInsuranceValuesJson),
            note.SubsequentEvents,
            AccrualAmounts.Text4(note.AuditorFeesAudit),
            AccrualAmounts.Text4(note.AuditorFeesOther),
            Structure(note.ExtraDisclosuresJson),
            note.UpdatedBy,
            LedgerDateFormat.Instant(note.UpdatedAt),
            SwissAnhangFteBands.All);
    }

    /// <summary>
    /// Builds the DTO of a fiscal year whose notes were never saved: the defaults, without an identifier.
    /// </summary>
    /// <param name="fiscalYearId">The fiscal year.</param>
    /// <returns>The DTO.</returns>
    public static SwissAnhangDto Defaults(Guid fiscalYearId) =>
        From(new SwissStatutoryNote(fiscalYearId)) with { Id = null };

    private static JsonElement? Structure(string? json) =>
        json is null ? null : JsonElement.Parse(json);
}
