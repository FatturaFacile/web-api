// <copyright file="JournalLetteringService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Letterings;

/// <summary>
/// Lettering (lettrage) of ledger lines (Laravel "JournalLetteringService"): the debits and credits of one account and partner that
/// cancel out get a shared code, in order of creation per tenant. The lettering is written to the FEC columns EcritureLet and DateLet.
/// Callers run it inside a transaction.
/// </summary>
/// <param name="letterings">The lettering repository.</param>
/// <param name="lines">The journal line repository.</param>
/// <param name="entries">The journal repository.</param>
public sealed class JournalLetteringService(IRepository<JournalLineLettering> letterings, IRepository<JournalLine> lines, IRepository<JournalEntry> entries)
{
    /// <summary>
    /// Letters lines of posted entries that share an account and a partner and cancel out.
    /// </summary>
    /// <param name="lineIds">The lines.</param>
    /// <param name="letteredOn">The date of the lettering.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The code that was assigned and the number of lines.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The lines are fewer than two or unknown, not posted, mixed, lettered already, or not balanced.</exception>
    public Task<LetteringResultDto> LetterAsync(IReadOnlyList<Guid> lineIds, DateOnly letteredOn, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lineIds);
        return LetterCoreAsync([.. lineIds.Distinct()], letteredOn, cancellationToken);
    }

    /// <summary>
    /// Removes a lettering.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of lines released.</returns>
    public Task<int> UnletterAsync(string code, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(code);
        return UnletterCoreAsync(code, cancellationToken);
    }

    /// <summary>
    /// Lists the letterings, one per code, with their lines.
    /// </summary>
    /// <param name="accountId">The account filter, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The letterings in order of code.</returns>
    public async Task<IReadOnlyList<LetteringDto>> ListAsync(Guid? accountId, CancellationToken cancellationToken)
    {
        var rows = accountId is { } account
            ? await letterings.ListAsync(l => l.AccountId == account, cancellationToken).ConfigureAwait(false)
            : await letterings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .GroupBy(l => l.LetteringCode, StringComparer.Ordinal)
                .OrderBy(g => g.Key, StringComparer.Ordinal)
                .Select(g => new LetteringDto(g.Key, LedgerDateFormat.Day(g.First().LetteredOn), g.First().AccountId, [.. g.Select(l => l.JournalLineId)])),
        ];
    }

    private async Task<LetteringResultDto> LetterCoreAsync(List<Guid> ids, DateOnly letteredOn, CancellationToken cancellationToken)
    {
        var found = await lines.ListAsync(l => ids.Contains(l.Id), cancellationToken).ConfigureAwait(false);
        if (found.Count != ids.Count || found.Count < 2)
        {
            throw LetteringErrors.LinesInvalid();
        }

        var entryIds = found.Select(l => l.JournalEntryId).Distinct().ToList();
        var posted = await entries.CountAsync(e => entryIds.Contains(e.Id) && (e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed), cancellationToken).ConfigureAwait(false);
        if (posted != entryIds.Count)
        {
            throw LetteringErrors.LinesNotPosted();
        }

        if (found.Select(l => l.AccountId).Distinct().Take(2).Count() != 1 || found.Select(l => l.PartnerId).Distinct().Take(2).Count() != 1)
        {
            throw LetteringErrors.LinesMixed();
        }

        if (await letterings.AnyAsync(l => ids.Contains(l.JournalLineId), cancellationToken).ConfigureAwait(false))
        {
            throw LetteringErrors.LinesAlreadyLettered();
        }

        if (AccrualAmounts.Round2(found.Sum(l => l.LedgerDebit() - l.LedgerCredit())) != 0m)
        {
            throw LetteringErrors.NotBalanced();
        }

        var code = await NextCodeAsync(cancellationToken).ConfigureAwait(false);
        foreach (var line in found)
        {
            await letterings.AddAsync(new JournalLineLettering(line.Id, line.AccountId, code, letteredOn), cancellationToken).ConfigureAwait(false);
        }

        return new LetteringResultDto(code, LedgerDateFormat.Day(letteredOn), found.Count);
    }

    private async Task<int> UnletterCoreAsync(string code, CancellationToken cancellationToken)
    {
        var rows = await letterings.ListAsync(l => l.LetteringCode == code, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            letterings.Remove(row);
        }

        return rows.Count;
    }

    private async Task<string> NextCodeAsync(CancellationToken cancellationToken)
    {
        var codes = (await letterings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).Select(l => l.LetteringCode).Distinct(StringComparer.Ordinal);
        var max = -1L;
        foreach (var code in codes)
        {
            max = Math.Max(max, LetteringCodes.Decode(code));
        }

        return LetteringCodes.Encode(max + 1);
    }
}
