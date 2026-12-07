// <copyright file="SwissVatLedgerReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Reads the VAT flows of a period from the general ledger with the <see cref="VatLedgerReader"/> of the VAT settlements: the
/// postings of the output and input VAT accounts of the tax settings become sales and purchase lines (a debit on an output account is
/// a credit note), and their totals feed the reconciliation. Without configured accounts the flows are empty.
/// </summary>
/// <param name="settings">The tax setting repository.</param>
/// <param name="reader">The VAT ledger reader.</param>
public sealed class SwissVatLedgerReader(IRepository<VatTaxSetting> settings, VatLedgerReader reader)
{
    /// <summary>
    /// The input VAT box a ledger purchase line is reported in.
    /// </summary>
    public const string InputTaxBox = "400";

    /// <summary>
    /// Reads the flows of a period.
    /// </summary>
    /// <param name="from">The first day of the period.</param>
    /// <param name="to">The last day of the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines and the totals.</returns>
    public Task<SwissVatLedgerFlow> ReadAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        ReadCoreAsync(from, to, cancellationToken);

    private static SwissVatSaleLineInput Sale(VatLedgerRow row)
    {
        var tax = row.OutputAmount;
        var rate = row.VatRate ?? 0m;
        var net = row.VatBase != 0m ? Math.Abs(row.VatBase) : rate > 0m ? Math.Round(Math.Abs(tax) * 100m / rate, 2, MidpointRounding.AwayFromZero) : 0m;
        return new SwissVatSaleLineInput(net, rate, Math.Abs(tax), SwissVatExemptionType.None, AfcBox: null, SssRate: null, IsCreditNote: tax < 0m);
    }

    private static SwissVatPurchaseLineInput Purchase(VatLedgerRow row)
    {
        var tax = row.InputAmount;
        return new SwissVatPurchaseLineInput(tax < 0m ? -Math.Abs(row.VatBase) : Math.Abs(row.VatBase), tax, InputTaxBox, IsDeductible: true);
    }

    private async Task<SwissVatLedgerFlow> ReadCoreAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var setting = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var values = (setting ?? new VatTaxSetting()).ToValues();
        var output = await reader.RowsAsync(VatSettlementCalculationService.AccountIds(values.OutputVatAccountIds), from, to, cancellationToken).ConfigureAwait(false);
        var input = await reader.RowsAsync(VatSettlementCalculationService.AccountIds(values.InputVatAccountIds), from, to, cancellationToken).ConfigureAwait(false);
        return new SwissVatLedgerFlow(
            [.. output.Where(static r => r.OutputAmount != 0m).Select(Sale)],
            [.. input.Where(static r => r.InputAmount != 0m).Select(Purchase)],
            output.Sum(static r => r.OutputAmount),
            input.Sum(static r => r.InputAmount));
    }
}
