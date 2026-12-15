// <copyright file="OpenItemFxRevaluationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.Ledger.FxRevaluations;

/// <summary>
/// The period-end revaluation of the open receivables and payables in a foreign currency (Laravel "OpenItemFxRevaluationService"), with
/// the convention Treasury uses for the bank accounts: the closing rate is the latest rate of the exchange rates on or before the date
/// (foreign units per accounting unit), the book value is the open amount at the historical rate of the line that opened the item, the
/// revalued value is the open amount divided by the closing rate, to the cent. The difference is posted per currency and control
/// account, in the accounting currency and without partner, against the unrealised exchange gain or loss account of the default
/// posting accounts, and is reversed automatically on the day after. Once per date, side, currency and account. Callers run it inside
/// a transaction.
/// </summary>
/// <param name="reader">The open item reader.</param>
/// <param name="policy">The unrealised gain policy.</param>
/// <param name="revaluations">The revaluation repository.</param>
/// <param name="rates">The exchange rate repository.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="postingAccounts">The default posting accounts.</param>
/// <param name="posting">The posting service.</param>
/// <param name="periods">The fiscal period resolver.</param>
/// <param name="actor">The signed-in user and the clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the revaluation: the open items, the rates, the accounts and the posting.")]
public sealed class OpenItemFxRevaluationService(
    FxOpenItemReader reader,
    UnrealisedGainPolicy policy,
    IRepository<FxRevaluation> revaluations,
    IRepository<ExchangeRate> rates,
    AccountingCurrency currency,
    LedgerPostingAccounts postingAccounts,
    JournalPostingService posting,
    FiscalPeriodResolver periods,
    ClosingActor actor)
{
    /// <summary>
    /// Revalues the open items at a date.
    /// </summary>
    /// <param name="date">The date of the revaluation.</param>
    /// <param name="foreignCurrency">The only currency to revalue, when stated.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revaluations, one per side, currency and control account.</returns>
    /// <exception cref="Exceptions.RequestValidationException">There is nothing to revalue, or a rate, a gain or loss account or the fiscal period is missing.</exception>
    public Task<IReadOnlyList<FxRevaluation>> RevalueAsync(DateOnly date, string? foreignCurrency, CancellationToken cancellationToken) =>
        RevalueCoreAsync(date, foreignCurrency, cancellationToken);

    private static string BuildLabel(FxOpenItemGroup group, DateOnly date, decimal rate) =>
        $"FX revaluation of open {group.Side}s in {group.Currency} at {LedgerDateFormat.Day(date)} (rate {rate.ToString("0.########", System.Globalization.CultureInfo.InvariantCulture)})";

    private async Task<IReadOnlyList<FxRevaluation>> RevalueCoreAsync(DateOnly date, string? foreignCurrency, CancellationToken cancellationToken)
    {
        var baseCurrency = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        var groups = await reader.ReadGroupsAsync(baseCurrency, date, foreignCurrency, cancellationToken).ConfigureAwait(false);
        if (groups.Count == 0)
        {
            throw JournalErrors.Posting($"No open receivable or payable in a foreign currency to revalue at {LedgerDateFormat.Day(date)}.");
        }

        var result = new List<FxRevaluation>();
        foreach (var group in groups)
        {
            result.Add(await RevalueGroupAsync(baseCurrency, date, group, cancellationToken).ConfigureAwait(false));
        }

        return result;
    }

    private async Task<FxRevaluation> RevalueGroupAsync(string baseCurrency, DateOnly date, FxOpenItemGroup group, CancellationToken cancellationToken)
    {
        var existing = (await revaluations.ListAsync(
                r => r.RevaluationDate == date && r.Side == group.Side && r.Currency == group.Currency && r.AccountId == group.AccountId,
                cancellationToken).ConfigureAwait(false))
            .FirstOrDefault();
        if (existing is not null)
        {
            return existing;
        }

        var rate = await ClosingRateAsync(baseCurrency, group.Currency, date, cancellationToken).ConfigureAwait(false);
        var book = AccrualAmounts.Round2(group.Book);
        var revalued = AccrualAmounts.Round2(group.Open / rate);
        var difference = revalued - book;
        var revaluation = new FxRevaluation(date, group.Side, group.Currency, group.AccountId, rate, group.Open, book, revalued, difference, group.Items);
        await revaluations.AddAsync(revaluation, cancellationToken).ConfigureAwait(false);
        if (difference != 0m)
        {
            await PostDifferenceAsync(revaluation, baseCurrency, date, group, cancellationToken).ConfigureAwait(false);
        }

        return revaluation;
    }

    private async Task PostDifferenceAsync(FxRevaluation revaluation, string baseCurrency, DateOnly date, FxOpenItemGroup group, CancellationToken cancellationToken)
    {
        var increasesBalance = revaluation.Difference > 0m;
        var isGain = string.Equals(group.Side, FxRevaluationSides.Receivable, StringComparison.Ordinal) == increasesBalance;
        var treatment = isGain ? await policy.ResolveAsync(cancellationToken).ConfigureAwait(false) : UnrealisedGainTreatments.Recognise;
        var heldBack = isGain && !string.Equals(treatment, UnrealisedGainTreatments.Recognise, StringComparison.Ordinal);
        LedgerAccount? provision = null;
        if (heldBack && string.Equals(treatment, UnrealisedGainTreatments.Provision, StringComparison.Ordinal))
        {
            provision = await postingAccounts.FindAsync(PostingAccountRoles.FxUnrealisedGainProvision, cancellationToken).ConfigureAwait(false);
        }

        if (heldBack && provision is null)
        {
            revaluation.Suppress(UnrealisedGainTreatments.Suppress);
            return;
        }

        var role = isGain ? PostingAccountRoles.FxUnrealisedGain : PostingAccountRoles.FxUnrealisedLoss;
        var counter = provision ?? await postingAccounts.RequireAsync(role, cancellationToken).ConfigureAwait(false);
        var applied = heldBack ? UnrealisedGainTreatments.Provision : UnrealisedGainTreatments.Recognise;
        var amount = Math.Abs(revaluation.Difference);
        var label = BuildLabel(group, date, revaluation.ClosingRate);
        var controlIsDebit = isGain;
        var control = new JournalPostingLine { AccountId = group.AccountId, Currency = baseCurrency, Description = label };
        var other = new JournalPostingLine { AccountId = counter.Id, Currency = baseCurrency, Description = label };
        JournalPostingLine[] lines = controlIsDebit
            ? [control with { DebitAmount = amount }, other with { CreditAmount = amount }]
            : [other with { DebitAmount = amount }, control with { CreditAmount = amount }];
        var period = await periods.ForDateAsync(date, cancellationToken).ConfigureAwait(false);
        var request = new JournalPostingRequest
        {
            FiscalPeriodId = period.Id,
            PostingDate = date,
            DocumentDate = date,
            JournalType = JournalTypes.Adjusting,
            Description = label,
            SourceDocumentType = JournalTypes.FxRevaluationSource,
            SourceDocumentId = revaluation.Id,
            AutoReverseOn = date.AddDays(1),
            BankBalanceManaged = true,
            Lines = lines,
        };
        var posted = await posting.CreateAndPostAsync(request, actor.Id, cancellationToken).ConfigureAwait(false);
        revaluation.Post(posted.Entry.Id, date.AddDays(1), heldBack, applied);
    }

    private async Task<decimal> ClosingRateAsync(string baseCurrency, string foreignCurrency, DateOnly date, CancellationToken cancellationToken)
    {
        var found = (await rates.ListAsync(r => r.Source == baseCurrency && r.Target == foreignCurrency && r.EffectiveDate <= date, cancellationToken).ConfigureAwait(false)).Where(r => r.IsReferenceRate)
            .OrderByDescending(r => r.EffectiveDate)
            .FirstOrDefault();
        return found is { Rate: > 0m } ? found.Rate : throw JournalErrors.Posting($"No {baseCurrency}/{foreignCurrency} exchange rate on or before {LedgerDateFormat.Day(date)}: synchronise the exchange rates first.");
    }
}
