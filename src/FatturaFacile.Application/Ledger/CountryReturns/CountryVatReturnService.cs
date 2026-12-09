// <copyright file="CountryVatReturnService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Builds the national VAT returns (Laravel "CountryVatReturnService"): it reads the posted lines on the VAT accounts of the tax
/// settings, groups them by rate and fills the form. Nothing is stored.
/// </summary>
/// <param name="settings">The VAT settings repository.</param>
/// <param name="reader">The VAT ledger reader.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="vatAccounts">The accounts the VAT is read from.</param>
public sealed class CountryVatReturnService(IRepository<VatTaxSetting> settings, VatLedgerReader reader, AccountingCurrency currency, VatAccountResolver vatAccounts)
{
    /// <summary>
    /// Builds the return of a form over a range of days.
    /// </summary>
    /// <param name="form">The form: "ustva", "modelo-303" or "ca3".</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="credit">The credit that is set against the VAT due.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The form is not one of the periodic forms.</exception>
    public Task<CountryVatReturnDto> BuildAsync(string form, DateOnly from, DateOnly to, decimal credit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        return BuildCoreAsync(form, from, to, credit, cancellationToken);
    }

    /// <summary>
    /// Builds the annual summary of the Spanish model 390.
    /// </summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary, with the result of each quarter.</returns>
    public async Task<CountryVatReturnDto> YearAsync(int year, CancellationToken cancellationToken)
    {
        var ledger = await LedgerAsync(new DateOnly(year, 1, 1), new DateOnly(year, 12, 31), cancellationToken).ConfigureAwait(false);
        var quarters = new List<CountryVatFigures>();
        for (var quarter = 0; quarter < Modelo390ReturnBuilder.Quarters; quarter++)
        {
            var first = new DateOnly(year, (quarter * 3) + 1, 1);
            quarters.Add(CountryVatFigures.FromLedger(ledger, first, first.AddMonths(3).AddDays(-1)));
        }

        return Modelo390ReturnBuilder.Build(year, quarters, await currency.CodeAsync(cancellationToken).ConfigureAwait(false));
    }

    private async Task<CountryVatReturnDto> BuildCoreAsync(string form, DateOnly from, DateOnly to, decimal credit, CancellationToken cancellationToken)
    {
        var ledger = await LedgerAsync(from, to, cancellationToken).ConfigureAwait(false);
        var figures = CountryVatFigures.FromLedger(ledger, from, to);
        var code = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        return form switch
        {
            CountryVatForms.Ustva => UstvaReturnBuilder.Build(figures, code, credit),
            CountryVatForms.Modelo303 => Modelo303ReturnBuilder.Build(figures, code, credit),
            CountryVatForms.Ca3 => Ca3ReturnBuilder.Build(figures, code, credit),
            _ => throw new ArgumentOutOfRangeException(nameof(form), form, "The VAT return form is not a periodic form."),
        };
    }

    private async Task<CountryVatLedger> LedgerAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var stored = ((await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? new VatTaxSetting()).ToValues();
        var values = await vatAccounts.EffectiveAsync(stored, country: null, cancellationToken).ConfigureAwait(false);
        var output = await reader.RowsAsync(VatSettlementCalculationService.AccountIds(values.OutputVatAccountIds), from, to, cancellationToken).ConfigureAwait(false);
        var input = await reader.RowsAsync(VatSettlementCalculationService.AccountIds(values.InputVatAccountIds), from, to, cancellationToken).ConfigureAwait(false);
        return new CountryVatLedger(output, input, values.OutputVatAccountIds.Count > 0 && values.InputVatAccountIds.Count > 0);
    }
}
