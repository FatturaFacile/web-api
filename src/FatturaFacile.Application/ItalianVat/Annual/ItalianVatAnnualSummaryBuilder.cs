// <copyright file="ItalianVatAnnualSummaryBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// Assembles the annual summary of a calculated year.
/// </summary>
/// <param name="annual">The annual.</param>
/// <param name="entries">The ItalianVatRegisterEntry repository.</param>
/// <param name="tenants">The Tenant repository.</param>
/// <param name="tenantProvider">The tenant provider.</param>
public sealed class ItalianVatAnnualSummaryBuilder(
    ItalianVatAnnualService annual,
    IRepository<ItalianVatRegisterEntry> entries,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider)
{
    /// <summary>Builds the summary.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    public async Task<ItalianVatAnnualSummary> BuildAsync(int year, CancellationToken cancellationToken)
    {
        var reconciliation = ItalianVatAnnualPresenter.Present(await annual.FindAsync(year, cancellationToken).ConfigureAwait(false));
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var found = await entries.ListAsync(e => e.Year == year, cancellationToken).ConfigureAwait(false);

        return new ItalianVatAnnualSummary(
            year,
            new ItalianVatTaxpayer(
                string.IsNullOrWhiteSpace(tenant?.LegalName) ? tenant?.Name ?? string.Empty : tenant.LegalName,
                tenant?.VatNumber ?? string.Empty,
                tenant?.FiscalCode ?? string.Empty),
            reconciliation.Status,
            reconciliation.IsReconciled,
            new ItalianVatSummaryRegisters(
                Register(found, ItalianVatVocabulary.Sales),
                Register(found, ItalianVatVocabulary.Purchases),
                Register(found, ItalianVatVocabulary.Receipts)),
            reconciliation.Periods,
            new ItalianVatAnnualResult(
                reconciliation.TotalOutputVat,
                reconciliation.TotalInputVat,
                reconciliation.ProRataPercentage.ToString(CultureInfo.InvariantCulture),
                reconciliation.ProRataAdjustment,
                reconciliation.PriorYearCredit,
                reconciliation.InterestTotal,
                reconciliation.PaidTotal,
                reconciliation.AnnualDebit,
                reconciliation.AnnualCredit,
                reconciliation.LedgerBalance,
                reconciliation.Difference));
    }

    /// <summary>
    /// Totals by rate and nature; credit notes are stored negative, so they subtract.
    /// </summary>
    /// <param name="entries">The entries.</param>
    /// <param name="registerType">The registerType.</param>
    /// <returns>The result.</returns>
    private static ItalianVatSummaryRegister Register(IReadOnlyList<ItalianVatRegisterEntry> entries, string registerType)
    {
        List<ItalianVatRegisterEntry> own = [.. entries.Where(e => string.Equals(e.RegisterType, registerType, StringComparison.Ordinal))];
        List<ItalianVatSummaryRow> rows =
        [
            .. own
                .GroupBy(e => (Rate: ItalianVatMoney.Text(e.VatRate), e.VatNature))
                .OrderBy(g => $"{g.Key.Rate}|{g.Key.VatNature}", StringComparer.Ordinal)
                .Select(g => new ItalianVatSummaryRow(
                    g.Key.Rate,
                    g.Key.VatNature,
                    ItalianVatMoney.Text(g.Sum(e => e.TaxableAmount)),
                    ItalianVatMoney.Text(g.Sum(e => e.VatAmount)),
                    ItalianVatMoney.Text(g.Sum(e => e.DeductibleVat)))),
        ];
        return new ItalianVatSummaryRegister(
            rows,
            new ItalianVatSummaryTotals(
                ItalianVatMoney.Text(own.Sum(e => e.TaxableAmount)),
                ItalianVatMoney.Text(own.Sum(e => e.VatAmount)),
                ItalianVatMoney.Text(own.Sum(e => e.DeductibleVat))));
    }
}
