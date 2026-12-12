// <copyright file="PortfolioLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// Resolves the accounts of a portfolio entry and books or describes it (Laravel "PortfolioLedgerPoster").
/// </summary>
/// <param name="roles">The accounts of the roles.</param>
/// <param name="defaults">The control and default accounts.</param>
/// <param name="poster">The journal poster.</param>
/// <param name="bankAccounts">The company bank accounts.</param>
/// <param name="accounts">The chart of accounts.</param>
public sealed class PortfolioLedger(
    AccountDefaultReader roles,
    LedgerDefaultAccounts defaults,
    LedgerSourcePoster poster,
    IRepository<BankAccount> bankAccounts,
    IRepository<LedgerAccount> accounts)
{
    /// <summary>Books an entry.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, or <see langword="null"/> when no line has an amount.</returns>
    public Task<Guid?> PostAsync(PortfolioEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return PostCoreAsync(entry, cancellationToken);
    }

    /// <summary>Describes an entry without booking it.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry with account codes and names.</returns>
    public Task<PortfolioAccountingDto> DescribeAsync(PortfolioEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return DescribeCoreAsync(entry, cancellationToken);
    }

    private static (string? Type, Guid? Id) Partner(PortfolioEffect effect, string account) => account switch
    {
        PortfolioPostingPlanner.Receivable => ("customer", effect.CustomerId),
        PortfolioPostingPlanner.Payable => ("supplier", effect.SupplierId ?? effect.EndorsedToSupplierId),
        _ => (null, null),
    };

    private async Task<Guid?> PostCoreAsync(PortfolioEntry entry, CancellationToken cancellationToken)
    {
        if (entry.Lines.Count == 0)
        {
            return null;
        }

        List<JournalPostingLine> lines = [];
        foreach (var line in entry.Lines)
        {
            var (type, partner) = Partner(entry.Effect, line.Account);
            lines.Add(new()
            {
                AccountId = await ResolveAsync(entry, line.Account, cancellationToken).ConfigureAwait(false),
                DebitAmount = line.Debit,
                CreditAmount = line.Credit,
                Description = line.Description,
                PartnerType = partner is null ? null : type,
                PartnerId = partner,
            });
        }

        var posted = await poster.PostAsync(
            new SourcePosting(entry.SourceType, entry.Effect.Id, entry.Date, entry.Description, lines, entry.Effect.EffectNumber, SourcePosting.NewEntryNumber(entry.NumberPrefix)),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private async Task<PortfolioAccountingDto> DescribeCoreAsync(PortfolioEntry entry, CancellationToken cancellationToken)
    {
        List<PortfolioAccountingLineDto> lines = [];
        foreach (var line in entry.Lines)
        {
            string code;
            string name;
            if (PortfolioAccountRoles.Find(line.Account) is null)
            {
                var id = await ResolveAsync(entry, line.Account, cancellationToken).ConfigureAwait(false);
                var account = await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
                (code, name) = (account?.AccountCode ?? string.Empty, account?.Name ?? string.Empty);
            }
            else
            {
                var role = await roles.PostingAccountAsync(line.Account, cancellationToken).ConfigureAwait(false);
                (code, name) = (role.Code, role.Name);
            }

            lines.Add(new(code, name, line.Debit, line.Credit, line.Description));
        }

        var debit = lines.Sum(l => l.DebitAmount);
        var credit = lines.Sum(l => l.CreditAmount);
        return new PortfolioAccountingDto(entry.Description, entry.Date, lines, debit, credit, debit == credit);
    }

    private async Task<Guid> ResolveAsync(PortfolioEntry entry, string account, CancellationToken cancellationToken)
    {
        switch (account)
        {
            case PortfolioPostingPlanner.Receivable:
                return await defaults.ReceivablesAsync(cancellationToken).ConfigureAwait(false);
            case PortfolioPostingPlanner.Payable:
                return await defaults.PayablesAsync(cancellationToken).ConfigureAwait(false);
            case PortfolioPostingPlanner.Bank:
                var bank = entry.BankAccountId is { } id ? await bankAccounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
                return bank?.GlAccountId ?? await defaults.BankAsync(entry.Effect.Currency, bank?.Iban, cancellationToken).ConfigureAwait(false);
            default:
                var role = await roles.PostingAccountAsync(account, cancellationToken).ConfigureAwait(false);
                return await defaults.ByCodeAsync(role.Code, role.Name, role.AccountType, role.NormalBalance, cancellationToken).ConfigureAwait(false);
        }
    }
}
