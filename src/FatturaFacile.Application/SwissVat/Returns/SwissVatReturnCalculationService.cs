// <copyright file="SwissVatReturnCalculationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Application.SwissVat.Bezugsteuer;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Calculates the Swiss VAT return of a period with <see cref="SwissVatCalculator"/> and
/// <see cref="SwissVatQuadraturaValidator"/>: the sales and the purchase lines come from the request or, each when it is not sent,
/// from the documents of the period (<see cref="SwissVatLedgerReader"/>); the confirmed reverse-charge entries and the approved
/// input tax adjustments of the period are taken in and linked to the return. A return is "validated" when its quadratura passed
/// and "calculated" otherwise; it is recalculated in place, and a finalized one is refused. The caller saves.
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="entries">The reverse-charge entry repository.</param>
/// <param name="adjustments">The input tax adjustment repository.</param>
/// <param name="configProvider">The Swiss VAT configuration provider.</param>
/// <param name="ledger">The reader of the source movements.</param>
/// <param name="taxpayer">The taxpayer identity.</param>
/// <param name="quadraturaTranslator">The translator of the quadratura report.</param>
public sealed class SwissVatReturnCalculationService(
    IRepository<SwissVatReturn> returns,
    IRepository<SwissVatBezugsteuerEntry> entries,
    IRepository<SwissVatInputTaxAdjustment> adjustments,
    SwissVatConfigProvider configProvider,
    SwissVatLedgerReader ledger,
    SwissVatTaxpayer taxpayer,
    SwissVatQuadraturaTranslator quadraturaTranslator)
{
    /// <summary>
    /// Gives the label of a period: "2026-Q1", "2026-S2" or "2026-03".
    /// </summary>
    /// <param name="periodType">The period type.</param>
    /// <param name="year">The year.</param>
    /// <param name="number">The number of the period.</param>
    /// <returns>The label.</returns>
    public static string Label(string periodType, int year, int number) => periodType switch
    {
        SwissVatVocabulary.FrequencyQuarterly => string.Create(CultureInfo.InvariantCulture, $"{year}-Q{number}"),
        "semiannual" => string.Create(CultureInfo.InvariantCulture, $"{year}-S{number}"),
        _ => string.Create(CultureInfo.InvariantCulture, $"{year}-{number:00}"),
    };

    /// <summary>
    /// Calculates the return of a period and stores the result in the return (created when the period has none yet).
    /// </summary>
    /// <param name="command">The period and the optional lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return, not saved yet.</returns>
    public Task<SwissVatReturn> CalculateAsync(CalculateSwissVatPeriodCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return CalculateCoreAsync(command, cancellationToken);
    }

    private static decimal AdjustmentBox(IEnumerable<SwissVatInputTaxAdjustment> approved, string box) =>
        approved.Where(a => string.Equals(a.AfcBox, box, StringComparison.Ordinal)).Sum(static a => a.AdjustmentAmountChf);

    private static IReadOnlyList<BezugsteuerEntryDto> EntryInputs(IEnumerable<SwissVatBezugsteuerEntry> relevant) =>
    [
        .. relevant.Select(static e => new BezugsteuerEntryDto(
            e.Id,
            e.SupplierName,
            e.SupplierCountry,
            e.InvoiceNumber ?? string.Empty,
            e.InvoiceDate,
            BezugsteuerCalculator.CategoryOf(e.ServiceCategory),
            e.Description,
            e.NetAmountChf,
            e.VatRatePercent,
            e.TaxAmountChf,
            e.DeductibleInputTaxChf,
            e.AfcBox,
            BezugsteuerCalculator.StatusOf(e.Status))),
    ];

    private async Task<SwissVatReturn> CalculateCoreAsync(CalculateSwissVatPeriodCommand command, CancellationToken cancellationToken)
    {
        var settings = await configProvider.ValuesAsync(cancellationToken).ConfigureAwait(false);
        var periodType = command.PeriodType ?? settings.ReportingFrequency;
        var year = command.FiscalYear.GetValueOrDefault();
        var number = command.PeriodNumber.GetValueOrDefault();
        var range = VatPeriodRange.Calendar(periodType, year, number)
            ?? throw SwissVatRefusals.Refuse("period_number", "The period number is not valid for the period type.");
        var existing = (await returns.ListAsync(r => r.FiscalYear == year && r.PeriodType == periodType && r.PeriodNumber == number, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is { IsLocked: true })
        {
            throw SwissVatRefusals.ReturnLocked(existing.PeriodLabel);
        }

        var swissReturn = existing ?? new SwissVatReturn(year, periodType, number, Label(periodType, year, number), range.From, range.To);
        var method = command.AccountingMethod ?? settings.AccountingMethod;
        var basis = command.ConsiderationBasis ?? settings.ConsiderationBasis;
        var isFlatRate = string.Equals(method, SwissVatVocabulary.AccountingSaldosteuersatz, StringComparison.Ordinal);
        var flow = await ledger.ReadAsync(range.From, range.To, cancellationToken).ConfigureAwait(false);
        var sales = command.SalesLines is null ? flow.Sales : [.. command.SalesLines.Select(static l => l.ToInput())];
        var purchases = command.PurchaseLines is null ? flow.Purchases : [.. command.PurchaseLines.Select(static l => l.ToInput())];
        var reviewed = await entries.ListAsync(
            e => e.InvoiceDate >= range.From && e.InvoiceDate <= range.To
                && (e.Status == SwissVatVocabulary.BezugsteuerConfirmed || e.Status == SwissVatVocabulary.BezugsteuerDeclared),
            cancellationToken).ConfigureAwait(false);
        var approved = await adjustments.ListAsync(
            a => a.EffectiveDate >= range.From && a.EffectiveDate <= range.To
                && (a.Status == SwissVatVocabulary.StatusApproved || a.Status == SwissVatVocabulary.StatusApplied),
            cancellationToken).ConfigureAwait(false);
        var box410 = isFlatRate ? 0m : AdjustmentBox(approved, "410");
        var box415 = isFlatRate ? 0m : AdjustmentBox(approved, "415");
        var box420 = isFlatRate ? 0m : AdjustmentBox(approved, "420");
        var input = new SwissVatCalculationInput(
            range.From,
            range.To,
            isFlatRate ? SwissVatMethod.Saldosteuersatz : SwissVatMethod.Effective,
            string.Equals(basis, SwissVatVocabulary.ConsiderationReceived, StringComparison.Ordinal) ? SwissVatConsiderationBasis.Received : SwissVatConsiderationBasis.Agreed,
            sales,
            purchases,
            EntryInputs(reviewed),
            box410,
            box415,
            box420,
            settings.SssRatePrimary,
            settings.SssRateSecondary,
            UseCommercial005Rounding: string.Equals(settings.RoundingMode, SwissVatVocabulary.RoundingChf005, StringComparison.Ordinal),
            ReductionsBox235: command.ReductionsBox235 ?? 0m,
            OtherFlowsBox900: command.OtherFlows?.Box900 ?? 0m,
            OtherFlowsBox910: command.OtherFlows?.Box910 ?? 0m);
        var result = SwissVatCalculator.Calculate(input);
        var pending = await SwissVatPendingEntries.CountAsync(entries, swissReturn, cancellationToken).ConfigureAwait(false);
        var tenant = await taxpayer.FindAsync(cancellationToken).ConfigureAwait(false);
        var quadratura = await quadraturaTranslator
            .TranslateAsync(SwissVatQuadraturaValidator.Validate(result, SwissVatTaxpayer.Uid(settings, tenant), pending), cancellationToken)
            .ConfigureAwait(false);
        swissReturn.ApplyCalculation(new SwissVatReturnFigures(
            method,
            basis,
            result.Box200TotalTurnover,
            result.Box289TotalDeductions,
            result.Box299TaxableTurnover,
            result.Box399TotalOutputTax,
            result.Box479TotalInputTax,
            result.Box500PayableAmount,
            result.Box510CreditAmount,
            result.GrossTurnover,
            result.InvoicedVatTotal,
            result.ForfeitedInputVat,
            result.SssRevenueAdjustment,
            result.BezugsteuerBase,
            result.BezugsteuerTax,
            box410,
            box415,
            box420,
            SwissVatReturnJson.AfcBoxes(result, SwissVatCalculator.DeclarationForm(result, settings.SssRateSecondary is not null)),
            quadratura.Passed,
            SwissVatReturnJson.Quadratura(quadratura),
            SwissVatReturnJson.Serialize(SwissVatReconciliation.Build(result, sales.Count, purchases.Count, reviewed.Count, approved.Count)),
            settings.DefaultCurrency));
        foreach (var entry in reviewed)
        {
            entry.AttachToReturn(swissReturn.Id);
            entries.Update(entry);
        }

        foreach (var adjustment in approved)
        {
            adjustment.AttachToReturn(swissReturn.Id);
            adjustments.Update(adjustment);
        }

        if (existing is null)
        {
            await returns.AddAsync(swissReturn, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            returns.Update(swissReturn);
        }

        return swissReturn;
    }
}
