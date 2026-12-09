// <copyright file="VatRegisterBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Builds a VAT register of the ledger (Laravel "VatRegisterService::linesOf"): the posted lines on the output (sales) or input
/// (purchases) VAT accounts of the VAT settings between two days. Credit notes appear with negative amounts. The numbering of the
/// register protocol (table "vat_registers") is not kept.
/// </summary>
/// <param name="settings">The VAT settings repository.</param>
/// <param name="reader">The VAT ledger reader.</param>
/// <param name="vatAccounts">The accounts the VAT is read from.</param>
public sealed class VatRegisterBook(IRepository<VatTaxSetting> settings, VatLedgerReader reader, VatAccountResolver vatAccounts)
{
    /// <summary>
    /// Builds a register.
    /// </summary>
    /// <param name="type">The register type (see <see cref="VatRegisterTypes"/>).</param>
    /// <param name="first">The first day.</param>
    /// <param name="last">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines and the totals.</returns>
    public Task<VatRegisterDto> BuildAsync(string type, DateOnly first, DateOnly last, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(type);
        return BuildCoreAsync(type, first, last, cancellationToken);
    }

    private async Task<VatRegisterDto> BuildCoreAsync(string type, DateOnly first, DateOnly last, CancellationToken cancellationToken)
    {
        var stored = ((await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? new VatTaxSetting()).ToValues();
        var values = await vatAccounts.EffectiveAsync(stored, country: null, cancellationToken).ConfigureAwait(false);
        var sales = string.Equals(type, VatRegisterTypes.Sales, StringComparison.Ordinal);
        var ids = VatSettlementCalculationService.AccountIds(sales ? values.OutputVatAccountIds : values.InputVatAccountIds);
        var rows = await reader.RowsAsync(ids, first, last, cancellationToken).ConfigureAwait(false);
        var lines = rows.Select(r =>
        {
            var vat = sales ? r.OutputAmount : r.InputAmount;
            return new VatRegisterLineDto(
                r.EntryId,
                LedgerDateFormat.Day(r.PostingDate),
                r.EntryNumber,
                r.LineNumber,
                r.AccountId,
                r.AccountCode,
                r.Description,
                r.VatCodeId,
                r.VatRate,
                r.VatTreatment,
                vat >= 0m ? r.VatBase : -r.VatBase,
                vat);
        }).ToList();
        return new VatRegisterDto(lines, new VatRegisterTotalsDto(lines.Count, lines.Sum(l => l.TaxableAmount), lines.Sum(l => l.VatAmount)));
    }
}
