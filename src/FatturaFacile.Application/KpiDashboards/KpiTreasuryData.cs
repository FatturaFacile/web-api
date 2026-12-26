// <copyright file="KpiTreasuryData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Exchange rates, bank balances and intercompany documents, read once per request.</summary>
/// <param name="rates">The exchange rates.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="balances">The bank balances.</param>
/// <param name="transactions">The intercompany transactions.</param>
/// <param name="companies">The legal entities.</param>
/// <param name="session">The request context.</param>
public sealed class KpiTreasuryData(
    IRepository<ExchangeRate> rates,
    IRepository<BankAccount> bankAccounts,
    IRepository<BankAccountBalance> balances,
    IRepository<CorporateIntercompanyTransaction> transactions,
    IRepository<Company> companies,
    KpiSession session)
{
    private Task<KpiFx>? _fx;
    private Task<IReadOnlyList<KpiCashBalance>>? _cash;
    private Task<IReadOnlyList<CorporateIntercompanyTransaction>>? _intercompany;

    /// <summary>The conversion with the reference rates.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conversion.</returns>
    public Task<KpiFx> FxAsync(CancellationToken cancellationToken) => _fx ??= ReadFxAsync(cancellationToken);

    /// <summary>The bank balances.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<IReadOnlyList<KpiCashBalance>> CashBalancesAsync(CancellationToken cancellationToken) => _cash ??= ReadCashAsync(cancellationToken);

    /// <summary>The posted intercompany transactions.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<IReadOnlyList<CorporateIntercompanyTransaction>> IntercompanyAsync(CancellationToken cancellationToken) => _intercompany ??= ReadIntercompanyAsync(cancellationToken);

    /// <summary>The legal entities of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers.</returns>
    public async Task<IReadOnlyList<Guid>> CompanyIdsAsync(CancellationToken cancellationToken)
    {
        var rows = await companies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(c => c.Id)];
    }

    private async Task<KpiFx> ReadFxAsync(CancellationToken cancellationToken)
    {
        var currency = await session.CurrencyAsync(cancellationToken).ConfigureAwait(false);
        var rows = await rates.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return new KpiFx(currency, rows);
    }

    private Task<IReadOnlyList<CorporateIntercompanyTransaction>> ReadIntercompanyAsync(CancellationToken cancellationToken) =>
        transactions.ListAsync(t => t.Status == CorporateIntercompanyVocabulary.StatusPosted, cancellationToken);

    private async Task<IReadOnlyList<KpiCashBalance>> ReadCashAsync(CancellationToken cancellationToken)
    {
        var currencies = (await bankAccounts.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id, a => a.Currency);
        var rows = await balances.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(b => currencies.ContainsKey(b.BankAccountId)).Select(b => new KpiCashBalance(b.BankAccountId, b.BalanceDate, currencies[b.BankAccountId], b.LedgerBalance))];
    }
}
