// <copyright file="EffectRegistrationPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// Books the registration of an effect (Laravel "PortfolioPostingPlanner::registration"): a receivable effect goes on hand against the
/// receivables, a payable bill closes the supplier debt.
/// </summary>
/// <param name="accounts">The accounts of the roles.</param>
/// <param name="defaults">The control and default accounts.</param>
/// <param name="poster">The journal poster.</param>
public sealed class EffectRegistrationPoster(AccountDefaultReader accounts, LedgerDefaultAccounts defaults, LedgerSourcePoster poster)
{
    /// <summary>Posts the entry of a registration.</summary>
    /// <param name="effect">The effect.</param>
    /// <param name="date">The day the effect was received or issued.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    public Task<Guid> PostAsync(PortfolioEffect effect, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(effect);
        return PostCoreAsync(effect, date, cancellationToken);
    }

    private async Task<Guid> PostCoreAsync(PortfolioEffect effect, DateOnly date, CancellationToken cancellationToken)
    {
        var lines = string.Equals(effect.Direction, EffectDirections.Receivable, StringComparison.Ordinal)
            ? await ReceivableLinesAsync(effect, cancellationToken).ConfigureAwait(false)
            : await PayableLinesAsync(effect, cancellationToken).ConfigureAwait(false);
        var posted = await poster.PostAsync(
            new SourcePosting(
                JournalTypes.PortfolioRegistrationSource,
                effect.Id,
                date,
                "Effetto " + effect.ProtocolNumber + ": registrazione",
                lines,
                effect.EffectNumber,
                SourcePosting.NewEntryNumber("EFF-REG")),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private async Task<Guid> RoleAccountAsync(string role, CancellationToken cancellationToken)
    {
        var account = await accounts.PostingAccountAsync(role, cancellationToken).ConfigureAwait(false);
        return await defaults.ByCodeAsync(account.Code, account.Name, account.AccountType, account.NormalBalance, cancellationToken).ConfigureAwait(false);
    }

    private async Task<List<JournalPostingLine>> ReceivableLinesAsync(PortfolioEffect effect, CancellationToken cancellationToken)
    {
        var onHand = await RoleAccountAsync(EffectTypes.IsCheck(effect.EffectType) ? PortfolioAccountRoles.ChecksOnHand : PortfolioAccountRoles.BillsInPortfolio, cancellationToken).ConfigureAwait(false);
        var receivables = await defaults.ReceivablesAsync(cancellationToken).ConfigureAwait(false);
        return
        [
            new() { AccountId = onHand, DebitAmount = effect.Amount, Description = "Ritiro effetto " + effect.EffectNumber },
            new() { AccountId = receivables, CreditAmount = effect.Amount, Description = "Chiusura crediti vs clienti", PartnerType = "customer", PartnerId = effect.CustomerId },
        ];
    }

    private async Task<List<JournalPostingLine>> PayableLinesAsync(PortfolioEffect effect, CancellationToken cancellationToken)
    {
        var payables = await defaults.PayablesAsync(cancellationToken).ConfigureAwait(false);
        var bills = await RoleAccountAsync(PortfolioAccountRoles.PayableBills, cancellationToken).ConfigureAwait(false);
        return
        [
            new() { AccountId = payables, DebitAmount = effect.Amount, Description = "Chiusura debiti vs fornitori", PartnerType = "supplier", PartnerId = effect.SupplierId },
            new() { AccountId = bills, CreditAmount = effect.Amount, Description = "Emissione cambiale passiva " + effect.EffectNumber },
        ];
    }
}
