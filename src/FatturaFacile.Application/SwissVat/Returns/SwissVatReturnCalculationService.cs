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
/// Calculates the Swiss VAT return of a period with the engine of the desktop client (<see cref="SwissVatCalculator"/> and
/// <see cref="SwissVatQuadraturaValidator"/>): the sales and purchase lines come from the request or, when it sends none, from the
/// VAT postings of the ledger (<see cref="SwissVatLedgerReader"/>); the confirmed reverse-charge entries and the approved input tax
/// adjustments of the period are taken in and linked to the return. A calculated return is recalculated in place; a finalized one
/// is refused. The caller saves.
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="entries">The reverse-charge entry repository.</param>
/// <param name="adjustments">The input tax adjustment repository.</param>
/// <param name="configProvider">The Swiss VAT configuration provider.</param>
/// <param name="ledger">The ledger reader.</param>
public sealed class SwissVatReturnCalculationService(
    IRepository<SwissVatReturn> returns,
    IRepository<SwissVatBezugsteuerEntry> entries,
    IRepository<SwissVatInputTaxAdjustment> adjustments,
    SwissVatConfigProvider configProvider,
    SwissVatLedgerReader ledger)
{
    /// <summary>
    /// The box a reduction of the consideration is reported in.
    /// </summary>
    public const string ReductionsBox = "235";

    /// <summary>
    /// Gives the label of a period: "2026-Q1", "2026-H2" or "2026-M03".
    /// </summary>
    /// <param name="periodType">The period type.</param>
    /// <param name="year">The year.</param>
    /// <param name="number">The number of the period.</param>
    /// <returns>The label.</returns>
    public static string Label(string periodType, int year, int number) => periodType switch
    {
        SwissVatVocabulary.FrequencyQuarterly => string.Create(CultureInfo.InvariantCulture, $"{year}-Q{number}"),
        "semiannual" => string.Create(CultureInfo.InvariantCulture, $"{year}-H{number}"),
        _ => string.Create(CultureInfo.InvariantCulture, $"{year}-M{number:00}"),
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

    private static IReadOnlyList<SwissVatSaleLineInput> SaleLines(CalculateSwissVatPeriodCommand command, SwissVatLedgerFlow flow)
    {
        List<SwissVatSaleLineInput> lines = command.SalesLines is null && command.PurchaseLines is null
            ? [.. flow.Sales]
            : [.. (command.SalesLines ?? []).Select(static l => l.ToInput())];
        lines.AddRange((command.OtherFlows ?? []).Select(static l => l.ToInput()));
        if (command.ReductionsBox235 is { } reductions && reductions > 0m)
        {
            lines.Add(new SwissVatSaleLineInput(reductions, TaxRate: 0m, TaxAmount: 0m, SwissVatExemptionType.None, ReductionsBox, SssRate: null, IsCreditNote: false));
        }

        return lines;
    }

    private static IReadOnlyList<SwissVatPurchaseLineInput> PurchaseLines(CalculateSwissVatPeriodCommand command, SwissVatLedgerFlow flow) =>
        command.SalesLines is null && command.PurchaseLines is null
            ? flow.Purchases
            : [.. (command.PurchaseLines ?? []).Select(static l => l.ToInput())];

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
            throw SwissVatRefusals.ReturnLocked();
        }

        var swissReturn = existing ?? new SwissVatReturn(year, periodType, number, Label(periodType, year, number), range.From, range.To);
        var method = command.AccountingMethod ?? settings.AccountingMethod;
        var basis = command.ConsiderationBasis ?? settings.ConsiderationBasis;
        var isFlatRate = string.Equals(method, SwissVatVocabulary.AccountingSaldosteuersatz, StringComparison.Ordinal);
        var flow = await ledger.ReadAsync(range.From, range.To, cancellationToken).ConfigureAwait(false);
        var relevantEntries = (await entries.ListAsync(e => e.InvoiceDate >= range.From && e.InvoiceDate <= range.To, cancellationToken).ConfigureAwait(false))
            .Where(e => e.SwissVatReturnId is null || e.SwissVatReturnId == swissReturn.Id)
            .ToList();
        var approved = (await adjustments.ListAsync(a => a.EffectiveDate >= range.From && a.EffectiveDate <= range.To && a.Status == SwissVatVocabulary.StatusApproved, cancellationToken).ConfigureAwait(false))
            .Where(a => a.SwissVatReturnId is null || a.SwissVatReturnId == swissReturn.Id)
            .ToList();
        var box410 = isFlatRate ? 0m : AdjustmentBox(approved, "410");
        var box415 = isFlatRate ? 0m : AdjustmentBox(approved, "415");
        var box420 = isFlatRate ? 0m : AdjustmentBox(approved, "420");
        var input = new SwissVatCalculationInput(
            range.From,
            range.To,
            isFlatRate ? SwissVatMethod.Saldosteuersatz : SwissVatMethod.Effective,
            string.Equals(basis, SwissVatVocabulary.ConsiderationReceived, StringComparison.Ordinal) ? SwissVatConsiderationBasis.Received : SwissVatConsiderationBasis.Agreed,
            SaleLines(command, flow),
            PurchaseLines(command, flow),
            EntryInputs(relevantEntries),
            box410,
            box415,
            box420,
            settings.SssRatePrimary,
            settings.SssRateSecondary,
            UseCommercial005Rounding: string.Equals(settings.RoundingMode, SwissVatVocabulary.RoundingChf005, StringComparison.Ordinal));
        var result = SwissVatCalculator.Calculate(input);
        var pending = relevantEntries.Count(static e => string.Equals(e.Status, SwissVatVocabulary.BezugsteuerDetected, StringComparison.Ordinal));
        var quadratura = SwissVatQuadraturaValidator.Validate(result, settings.UidMwst, pending);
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
            SwissVatReturnJson.AfcBoxes(result, method),
            quadratura.Passed,
            SwissVatReturnJson.Quadratura(quadratura),
            SwissVatReturnJson.Serialize(SwissVatReconciliation.Build(result, flow))));
        foreach (var entry in relevantEntries)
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
