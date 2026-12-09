// <copyright file="VatAnnualReconciliationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Reconciles a year of VAT settlements with the ledger. The ledger VAT is read without the settlement entries, so it is the VAT
/// of the operations; a settlement under a flat regime is compared before the flat-rate adjustment and the forfeited input VAT.
/// </summary>
/// <param name="settlements">The settlement repository.</param>
/// <param name="settings">The VAT settings repository.</param>
/// <param name="reader">The VAT ledger reader.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="vatAccounts">The accounts the VAT is read from.</param>
public sealed class VatAnnualReconciliationService(
    IRepository<VatSettlement> settlements,
    IRepository<VatTaxSetting> settings,
    VatLedgerReader reader,
    AccountingCurrency currency,
    VatAccountResolver vatAccounts)
{
    private const decimal Tolerance = 0.01m;

    /// <summary>
    /// Reconciles a year.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation.</returns>
    public async Task<VatAnnualReconciliationDto> ReconcileAsync(int year, CancellationToken cancellationToken)
    {
        var stored = ((await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? new VatTaxSetting()).ToValues();

        // The annual reconciliation is the Swiss one: its standard accounts apply (Laravel resolves them for "CH").
        var values = await vatAccounts.EffectiveAsync(stored, "CH", cancellationToken).ConfigureAwait(false);
        var periodicity = values.Periodicity ?? VatPeriodicities.Monthly;
        var found = (await settlements.ListAsync(s => s.Year == year, cancellationToken).ConfigureAwait(false)).OrderBy(s => s.PeriodFrom).ToList();
        var expected = VatPeriodRange.MaxPeriod(periodicity);
        List<int> missing = [.. Enumerable.Range(1, expected).Where(n => !found.Exists(s => string.Equals(s.PeriodType, periodicity, StringComparison.Ordinal) && s.Period == n))];
        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var outputs = await reader.RowsAsync(VatSettlementCalculationService.AccountIds(values.OutputVatAccountIds), first, last, cancellationToken).ConfigureAwait(false);
        var inputs = await reader.RowsAsync(VatSettlementCalculationService.AccountIds(values.InputVatAccountIds), first, last, cancellationToken).ConfigureAwait(false);
        var ledgerOutput = Math.Round(outputs.Sum(r => r.OutputAmount), VatSettlement.TaxDecimals, MidpointRounding.AwayFromZero);
        var ledgerInput = Math.Round(inputs.Sum(r => r.InputAmount), VatSettlement.TaxDecimals, MidpointRounding.AwayFromZero);
        var settledOutput = found.Sum(s => s.OutputVatAmount + s.FlatRateAdjustmentAmount);
        var settledInput = found.Sum(s => s.InputVatAmount + s.GrossInputVatForfeited);
        var outputDifference = ledgerOutput - settledOutput;
        var inputDifference = ledgerInput - settledInput;
        return new VatAnnualReconciliationDto(
            year,
            await currency.CodeAsync(cancellationToken).ConfigureAwait(false),
            periodicity,
            expected,
            missing,
            [.. found.Select(VatAnnualPeriodDto.From)],
            found.Sum(s => s.OutputVatAmount),
            found.Sum(s => s.InputVatAmount),
            found.Sum(s => s.PayableAmount),
            found.Where(s => string.Equals(s.Status, VatSettlementStatuses.Paid, StringComparison.Ordinal)).Sum(s => s.PayableAmount),
            found.Sum(s => s.InterestAmount),
            ledgerOutput,
            ledgerInput,
            outputDifference,
            inputDifference,
            missing.Count == 0 && Math.Abs(outputDifference) < Tolerance && Math.Abs(inputDifference) < Tolerance);
    }
}
