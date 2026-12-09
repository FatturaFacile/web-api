// <copyright file="ManualJournalService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Journals written by hand (prima nota manuale), recurring runs and posted templates (Laravel "ManualJournalService"). They go through
/// the posting service like every other entry; on top of it this service enforces the rules of the chart of accounts for manual postings
/// and the four-eyes principle: when the tenant requires it, a manual journal waits for the approval of a person other than the one
/// who wrote or submitted it. Callers run it inside a transaction.
/// </summary>
/// <param name="posting">The posting service.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="settings">The ledger settings repository.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="actor">The signed-in user and the clock.</param>
public sealed class ManualJournalService(
    JournalPostingService posting,
    IRepository<LedgerAccount> accounts,
    IRepository<LedgerSetting> settings,
    IRepository<JournalEntry> entries,
    ClosingActor actor)
{
    /// <summary>
    /// Saves a manual journal. Asked as posted, it is posted at once, or kept waiting for approval when the tenant requires a second
    /// person for its amount; asked as a draft, it is only saved. The parallel books are written with it, numbered after the first.
    /// </summary>
    /// <param name="request">The journal and the extra books.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal of its own book with its lines.</returns>
    /// <exception cref="RequestValidationException">A line breaks a rule of its account, or the journal is refused.</exception>
    public Task<PostedJournal> CreateAsync(ManualJournalRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CreateCoreAsync(request, cancellationToken);
    }

    /// <summary>
    /// Sends a draft to approval.
    /// </summary>
    /// <param name="journalId">The journal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal with its lines.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The journal does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The journal is not a draft.</exception>
    public async Task<PostedJournal> SubmitAsync(Guid journalId, CancellationToken cancellationToken)
    {
        var entry = await entries.GetByIdAsync(journalId, cancellationToken).ConfigureAwait(false) ?? throw JournalErrors.JournalMissing();
        if (!entry.IsDraft)
        {
            throw JournalErrors.NotDraftForSubmit(entry.Status);
        }

        entry.Submit(actor.UtcNow, actor.Id);
        entries.Update(entry);
        return new PostedJournal(entry, await posting.LinesOfAsync(entry.Id, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Approves a journal waiting for approval and posts it. The approver must be another person than the author and the submitter.
    /// </summary>
    /// <param name="journalId">The journal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The posted journal with its lines.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The journal does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The journal does not wait for approval.</exception>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The approver wrote or submitted the journal.</exception>
    public async Task<PostedJournal> ApproveAsync(Guid journalId, CancellationToken cancellationToken)
    {
        var entry = await entries.GetByIdAsync(journalId, cancellationToken).ConfigureAwait(false) ?? throw JournalErrors.JournalMissing();
        if (!entry.IsPendingApproval)
        {
            throw JournalErrors.NotPendingForApprove(entry.Status);
        }

        var approver = actor.Id;
        if (entry.CreatedBy == approver || entry.SubmittedBy == approver)
        {
            throw JournalErrors.SamePerson();
        }

        entry.Approve(actor.UtcNow, approver);
        return await posting.PostDraftAsync(entry.Id, approver, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Rejects a journal waiting for approval; it stays in the ledger as rejected, never posted.
    /// </summary>
    /// <param name="journalId">The journal.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal with its lines.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The journal does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The journal does not wait for approval.</exception>
    public async Task<PostedJournal> RejectAsync(Guid journalId, string reason, CancellationToken cancellationToken)
    {
        var entry = await entries.GetByIdAsync(journalId, cancellationToken).ConfigureAwait(false) ?? throw JournalErrors.JournalMissing();
        if (!entry.IsPendingApproval)
        {
            throw JournalErrors.NotPendingForReject(entry.Status);
        }

        entry.Reject(actor.UtcNow, actor.Id, reason);
        entries.Update(entry);
        return new PostedJournal(entry, await posting.LinesOfAsync(entry.Id, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Posts a draft directly, when the tenant does not require approval for its amount.
    /// </summary>
    /// <param name="journalId">The journal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The posted journal with its lines.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The journal does not exist.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The journal needs approval first.</exception>
    public async Task<PostedJournal> PostDraftAsync(Guid journalId, CancellationToken cancellationToken)
    {
        var entry = await entries.GetByIdAsync(journalId, cancellationToken).ConfigureAwait(false) ?? throw JournalErrors.JournalMissing();
        var lines = await posting.LinesOfAsync(entry.Id, cancellationToken).ConfigureAwait(false);
        await AssertNoApprovalNeededAsync(entry, lines, cancellationToken).ConfigureAwait(false);
        return await posting.PostDraftAsync(entry.Id, actor.Id, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Checks that every line's account exists in the tenant, is active, accepts direct and manual postings and the currency of the
    /// line, and carries a cost center when the account requires one.
    /// </summary>
    /// <param name="lines">The lines.</param>
    /// <param name="currency">The currency of the journal, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines are accepted.</returns>
    /// <exception cref="RequestValidationException">A line breaks a rule of its account; the errors are keyed "lines.{index}.account_id".</exception>
    public Task AssertManualLinesAsync(IReadOnlyList<JournalPostingLine> lines, string? currency, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return AssertManualLinesCoreAsync(lines, currency, cancellationToken);
    }

    private static string? AccountProblem(LedgerAccount account, JournalPostingLine line, string? currency)
    {
        if (!account.IsActive)
        {
            return $"Account {account.AccountCode} is not active.";
        }

        if (!account.IsPostable)
        {
            return $"Account {account.AccountCode} is a structural grouping node and does not accept direct postings.";
        }

        if (!account.AllowsManualPosting)
        {
            return $"Account {account.AccountCode} accepts only automatic postings.";
        }

        if (account.AllowedCurrencies.Count == 0)
        {
            return null;
        }

        var lineCurrency = (line.Currency ?? currency ?? string.Empty).ToUpperInvariant();
        var allowed = account.AllowedCurrencies.Select(c => c.ToUpperInvariant()).ToList();
        return lineCurrency.Length > 0 && !allowed.Contains(lineCurrency, StringComparer.Ordinal)
            ? $"Currency {lineCurrency} is not allowed for account {account.AccountCode}."
            : null;
    }

    private static List<LedgerBook> SiblingBooks(string ledgerType, IReadOnlyList<string> codes)
    {
        var own = LedgerBookCodes.FromApi(ledgerType);
        var books = new List<LedgerBook>();
        foreach (var code in codes)
        {
            var book = LedgerBookCodes.FromApi(code);
            if (book != own && !books.Contains(book))
            {
                books.Add(book);
            }
        }

        return books;
    }

    private async Task AssertManualLinesCoreAsync(IReadOnlyList<JournalPostingLine> lines, string? currency, CancellationToken cancellationToken)
    {
        var ids = lines.Select(l => l.AccountId).Distinct().ToList();
        var known = (await accounts.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            if (!known.TryGetValue(line.AccountId, out var account))
            {
                errors[prefix + "account_id"] = ["The account does not belong to the chart of accounts of this tenant."];
                continue;
            }

            var problem = AccountProblem(account, line, currency);
            if (problem is not null)
            {
                errors[prefix + "account_id"] = [problem];
            }
            else if (account.IsCostCenterMandatory && line.CostCenterId is null)
            {
                errors[prefix + "cost_center_id"] = [$"Account {account.AccountCode} requires a cost centre."];
            }
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }

    private async Task<PostedJournal> CreateCoreAsync(ManualJournalRequest request, CancellationToken cancellationToken)
    {
        var journal = request.Journal;
        var lines = await WithAccountDefaultsAsync(journal.Lines, cancellationToken).ConfigureAwait(false);
        await AssertManualLinesAsync(lines, currency: null, cancellationToken).ConfigureAwait(false);
        var needsApproval = string.Equals(journal.Status, JournalStatuses.Posted, StringComparison.Ordinal)
            && await ApprovalRequiredAsync(lines.Sum(l => JournalAmounts.Ledger(l.DebitAmount)), cancellationToken).ConfigureAwait(false);
        var number = string.IsNullOrWhiteSpace(journal.EntryNumber) ? JournalPostingService.NewEntryNumber(actor.UtcNow) : journal.EntryNumber;
        var main = journal with
        {
            Lines = lines,
            EntryNumber = number,
            Status = needsApproval ? JournalStatuses.PendingApproval : journal.Status,
        };
        List<JournalPostingRequest> requests =
        [
            main,
            ..SiblingBooks(journal.LedgerType, request.PostToLedgers).Select(book => main with
            {
                EntryNumber = number + "-L" + book.ToCode(), LedgerType = book.ToApiName(),
            }),
        ];
        var written = await posting.CreateAndPostManyAsync(requests, actor.Id, cancellationToken).ConfigureAwait(false);
        var first = written[0];
        if (needsApproval)
        {
            first.Entry.RecordSubmission(actor.UtcNow, actor.Id);
            entries.Update(first.Entry);
        }

        return first;
    }

    private async Task<IReadOnlyList<JournalPostingLine>> WithAccountDefaultsAsync(IReadOnlyList<JournalPostingLine> lines, CancellationToken cancellationToken)
    {
        var ids = lines.Select(l => l.AccountId).Distinct().ToList();
        var defaults = (await accounts.ListAsync(a => ids.Contains(a.Id) && a.DefaultCostCenterId != null, cancellationToken).ConfigureAwait(false))
            .ToDictionary(a => a.Id, a => a.DefaultCostCenterId);
        return
        [
            .. lines.Select(l => l.CostCenterId is null && defaults.TryGetValue(l.AccountId, out var costCenter) ? l with { CostCenterId = costCenter } : l),
        ];
    }

    private async Task<bool> ApprovalRequiredAsync(decimal total, CancellationToken cancellationToken)
    {
        var setting = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return setting?.RequiresApprovalFor(total) == true;
    }

    private async Task AssertNoApprovalNeededAsync(JournalEntry entry, IReadOnlyList<JournalLine> lines, CancellationToken cancellationToken)
    {
        if (entry.IsPendingApproval || (entry.IsDraft && await ApprovalRequiredAsync(lines.Sum(l => l.LedgerDebit()), cancellationToken).ConfigureAwait(false)))
        {
            throw JournalErrors.NeedsApproval();
        }
    }
}
