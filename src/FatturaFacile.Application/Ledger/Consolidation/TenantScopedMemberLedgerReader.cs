// <copyright file="TenantScopedMemberLedgerReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Reads the figures of a member company from its own ledger: the statutory book of the member tenant, read through the ledger report
/// reader in the scope of that tenant. Balance sheet accounts are cumulative to the end of the period (closing journals included), income
/// statement accounts cover the fiscal year to date (closing journals left out), so the figures are those of the balance sheet and the
/// income statement of the member.
/// </summary>
/// <param name="scope">The tenant scope switch.</param>
/// <param name="reader">The ledger postings reader.</param>
/// <param name="tenants">The tenant repository.</param>
public sealed class TenantScopedMemberLedgerReader(MemberTenantScope scope, LedgerReportReader reader, IRepository<Tenant> tenants) : IMemberLedgerReader
{
    private static readonly string[] BalanceSheetTypes = [LedgerAccountTypes.Asset, LedgerAccountTypes.Wip, LedgerAccountTypes.Liability, LedgerAccountTypes.Equity];

    /// <inheritdoc/>
    public Task<MemberLedger> ReadAsync(Guid tenantId, DateOnly yearStart, DateOnly periodEnd, CancellationToken cancellationToken) =>
        scope.RunAsAsync(tenantId, () => ReadCoreAsync(tenantId, yearStart, periodEnd, cancellationToken));

    private async Task<MemberLedger> ReadCoreAsync(Guid tenantId, DateOnly yearStart, DateOnly periodEnd, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        var currency = string.IsNullOrWhiteSpace(tenant?.DefaultCurrency) ? AccountingCurrency.Fallback : tenant.DefaultCurrency.ToUpperInvariant();
        var filter = ReportFilter.From(ledger: null, costCenterId: null, profitCenterId: null, projectId: null);
        var cumulative = await reader.MovementsAsync(first: null, periodEnd, filter, excludeClosing: false, cancellationToken).ConfigureAwait(false);
        var year = await reader.MovementsAsync(yearStart, periodEnd, filter, excludeClosing: true, cancellationToken).ConfigureAwait(false);
        var accounts = cumulative.Where(m => BalanceSheetTypes.Contains(m.AccountType, StringComparer.Ordinal))
            .Concat(year.Where(m => LedgerBalanceReader.IncomeTypes.Contains(m.AccountType, StringComparer.Ordinal)))
            .Where(m => m.Net != 0m)
            .OrderBy(m => m.AccountCode, StringComparer.Ordinal)
            .Select(m => new MemberAccountBalance(m.AccountId, m.AccountCode, m.AccountName, m.AccountType, m.Net))
            .ToList();
        return new MemberLedger(currency, accounts);
    }
}
