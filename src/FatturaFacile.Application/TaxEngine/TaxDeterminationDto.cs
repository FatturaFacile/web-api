// <copyright file="TaxDeterminationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The VAT treatment of a document line.</summary>
/// <param name="MatchedRule">The rule.</param>
/// <param name="Strategy">The national strategy.</param>
/// <param name="DecisionTrace">The rules looked at.</param>
/// <param name="VatCode">The code of the document.</param>
/// <param name="RateVatCode">The code the rate was read from.</param>
/// <param name="ActiveRateInterval">The rate in force on the supply date.</param>
/// <param name="SdiNaturaCodeIt">The SDI Natura.</param>
/// <param name="EstvFormCodeCh">The AFC / ESTV cipher.</param>
/// <param name="DestinationCountry">The country whose rate applies.</param>
/// <param name="MandatoryInvoiceLegalWording">The wording.</param>
/// <param name="Flags">Handling flags.</param>
/// <param name="Warnings">Warnings.</param>
/// <param name="Notes">Notes.</param>
/// <param name="Thresholds">The thresholds used.</param>
/// <param name="IsProRataSplit">Whether split.</param>
/// <param name="ProRata">The allocation.</param>
/// <param name="LineItems">The calculated lines.</param>
/// <param name="Totals">The totals.</param>
public sealed record TaxDeterminationDto(
    TaxMatchedRuleDto MatchedRule,
    string Strategy,
    IReadOnlyList<TaxTraceStepDto> DecisionTrace,
    TaxVatCodeDto VatCode,
    TaxVatCodeDto RateVatCode,
    TaxRateIntervalDto? ActiveRateInterval,
    string? SdiNaturaCodeIt,
    string? EstvFormCodeCh,
    string DestinationCountry,
    TaxWordingsDto MandatoryInvoiceLegalWording,
    IReadOnlyList<string> Flags,
    IReadOnlyList<TaxMessageDto> Warnings,
    IReadOnlyList<TaxMessageDto> Notes,
    TaxThresholdsDto Thresholds,
    bool IsProRataSplit,
    ProRataDto ProRata,
    IReadOnlyList<TaxLineDto> LineItems,
    TaxTotalsDto Totals)
{
    /// <summary>Gets the lines written to the ledger; only sent when the line is recorded.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TaxLedgerEntryDto>? LedgerEntries { get; init; }
}
