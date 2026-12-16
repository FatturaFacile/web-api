// <copyright file="FxRevaluationPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Currencies.Settings;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>
/// Posts a revaluation to the ledger (Laravel "PostFxRevaluationHandler::postEntry"): one entry for the whole revaluation, per control
/// account and counter account the net difference, gains against the gain (or provision) account, losses against the loss account.
/// Suppressed gains and neutral lines post nothing.
/// </summary>
/// <param name="ledgerAccounts">The ledger accounts.</param>
/// <param name="postingAccounts">The default posting accounts.</param>
/// <param name="posting">The posting service.</param>
/// <param name="periods">The fiscal period resolver.</param>
/// <param name="actor">The signed-in user.</param>
public sealed class FxRevaluationPoster(
    IRepository<LedgerAccount> ledgerAccounts,
    LedgerPostingAccounts postingAccounts,
    JournalPostingService posting,
    FiscalPeriodResolver periods,
    ClosingActor actor)
{
    /// <summary>Posts the entry of a revaluation.</summary>
    /// <param name="revaluation">The revaluation.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="settings">The currency settings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when nothing has to be posted.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A line has no account, or a counter account is missing.</exception>
    public Task<Guid?> PostAsync(CurrencyFxRevaluation revaluation, IReadOnlyList<CurrencyFxRevaluationLine> lines, EffectiveCurrencySettings settings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(revaluation);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(settings);
        return PostCoreAsync(revaluation, lines, settings, cancellationToken);
    }

    private static bool IsPosted(CurrencyFxRevaluationLine line) =>
        !string.Equals(line.Result, CurrencyFxResults.Neutral, StringComparison.Ordinal)
        && !(string.Equals(line.Treatment, UnrealisedGainTreatments.Suppress, StringComparison.Ordinal) && string.Equals(line.Result, CurrencyFxResults.Gain, StringComparison.Ordinal));

    private static Guid? ConfiguredAccount(EffectiveCurrencySettings settings, bool isLoss, bool provision) =>
        (isLoss, provision) switch
        {
            (true, _) => settings.LossAccountId,
            (false, true) => settings.GainProvisionAccountId,
            _ => settings.GainAccountId,
        };

    private static string AccountRole(bool isLoss, bool provision) =>
        (isLoss, provision) switch
        {
            (true, _) => PostingAccountRoles.FxUnrealisedLoss,
            (false, true) => PostingAccountRoles.FxUnrealisedGainProvision,
            _ => PostingAccountRoles.FxUnrealisedGain,
        };

    private async Task<Guid> CounterAsync(CurrencyFxRevaluationLine line, EffectiveCurrencySettings settings, CancellationToken cancellationToken)
    {
        var isLoss = string.Equals(line.Result, CurrencyFxResults.Loss, StringComparison.Ordinal);
        var provision = !isLoss && string.Equals(line.Treatment, UnrealisedGainTreatments.Provision, StringComparison.Ordinal);
        var configured = ConfiguredAccount(settings, isLoss, provision);
        if (configured is { } id && (await ledgerAccounts.ListAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false)).Count > 0)
        {
            return id;
        }

        var role = AccountRole(isLoss, provision);
        return (await postingAccounts.RequireAsync(role, cancellationToken).ConfigureAwait(false)).Id;
    }

    private async Task<Guid?> PostCoreAsync(CurrencyFxRevaluation revaluation, IReadOnlyList<CurrencyFxRevaluationLine> lines, EffectiveCurrencySettings settings, CancellationToken cancellationToken)
    {
        var pairs = new Dictionary<(Guid Control, Guid Counter, string Result), decimal>();
        foreach (var line in lines.Where(IsPosted))
        {
            var control = line.AccountId ?? throw FxRevaluationErrors.LineAccountMissing(line.Reference);
            var counter = await CounterAsync(line, settings, cancellationToken).ConfigureAwait(false);
            var key = (control, counter, line.Result);
            pairs[key] = pairs.GetValueOrDefault(key) + Math.Abs(line.Difference);
        }

        var label = $"FX revaluation at {revaluation.PeriodEnd.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";
        var entryLines = new List<JournalPostingLine>();
        foreach (var ((control, counter, result), total) in pairs)
        {
            var amount = Math.Round(total, 2, MidpointRounding.AwayFromZero);
            if (amount == 0m)
            {
                continue;
            }

            var controlLine = new JournalPostingLine { AccountId = control, Currency = settings.FunctionalCurrency, Description = label };
            var counterLine = new JournalPostingLine { AccountId = counter, Currency = settings.FunctionalCurrency, Description = label };

            // A gain raises an asset (or lowers a liability): debit the control account; a loss is the opposite.
            if (string.Equals(result, CurrencyFxResults.Gain, StringComparison.Ordinal))
            {
                entryLines.Add(controlLine with { DebitAmount = amount });
                entryLines.Add(counterLine with { CreditAmount = amount });
            }
            else
            {
                entryLines.Add(counterLine with { DebitAmount = amount });
                entryLines.Add(controlLine with { CreditAmount = amount });
            }
        }

        if (entryLines.Count == 0)
        {
            return null;
        }

        var period = await periods.ForDateAsync(revaluation.PeriodEnd, cancellationToken).ConfigureAwait(false);
        var posted = await posting.CreateAndPostAsync(
            new JournalPostingRequest
            {
                FiscalPeriodId = period.Id,
                PostingDate = revaluation.PeriodEnd,
                DocumentDate = revaluation.PeriodEnd,
                JournalType = JournalTypes.Adjusting,
                Description = label,
                SourceDocumentType = JournalTypes.CurrencyFxRevaluationSource,
                SourceDocumentId = revaluation.Id,
                BankBalanceManaged = true,
                Lines = entryLines,
            },
            actor.Id,
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
