// <copyright file="RecurringJournalService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Recurring journals (Laravel "RecurringJournalService"): a balanced template posted at every due date. Each run is a manual journal of
/// the template lines on the due date, in the fiscal period of that date, subject to the same approval policy as any manual journal; a
/// template can ask for every run to be reversed on the next day. Callers run it inside a transaction.
/// </summary>
/// <param name="templates">The recurring journal repository.</param>
/// <param name="runs">The run repository.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="manual">The manual journal service.</param>
/// <param name="posting">The posting service.</param>
/// <param name="periods">The fiscal period resolver.</param>
public sealed class RecurringJournalService(
    IRepository<RecurringJournal> templates,
    IRepository<RecurringJournalRun> runs,
    IRepository<JournalEntry> entries,
    ManualJournalService manual,
    JournalPostingService posting,
    FiscalPeriodResolver periods)
{
    /// <summary>
    /// Saves a template. The lines must balance and respect the manual posting rules of their accounts.
    /// </summary>
    /// <param name="draft">The template fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved template.</returns>
    /// <exception cref="RequestValidationException">The lines do not balance or break a rule of their account.</exception>
    public Task<RecurringJournal> CreateAsync(RecurringJournalDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return CreateCoreAsync(draft, cancellationToken);
    }

    /// <summary>
    /// Pauses, resumes or ends a template. An ended template is never run again.
    /// </summary>
    /// <param name="templateId">The template.</param>
    /// <param name="status">The new status: active, paused or ended.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template with its new status.</returns>
    /// <exception cref="EntityNotFoundException">The template does not exist.</exception>
    /// <exception cref="ConflictException">The template has ended.</exception>
    public async Task<RecurringJournal> ChangeStatusAsync(Guid templateId, string status, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(templateId, cancellationToken).ConfigureAwait(false) ?? throw JournalErrors.RecurringMissing();
        if (string.Equals(template.Status, RecurringStatuses.Ended, StringComparison.Ordinal))
        {
            throw JournalErrors.RecurringHasEnded();
        }

        template.ChangeStatus(status);
        templates.Update(template);
        return template;
    }

    /// <summary>
    /// Posts the next due run of a template, if it is due on or before the date. A run already posted for its date is returned as it
    /// is.
    /// </summary>
    /// <param name="templateId">The template.</param>
    /// <param name="asOf">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal of the run with its lines.</returns>
    /// <exception cref="EntityNotFoundException">The template does not exist.</exception>
    /// <exception cref="ConflictException">The template is not active or nothing is due.</exception>
    public async Task<PostedJournal> RunNextAsync(Guid templateId, DateOnly asOf, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(templateId, cancellationToken).ConfigureAwait(false) ?? throw JournalErrors.RecurringMissing();
        return await RunNextAsync(template, asOf, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Posts every run due on or before the date for all active templates. A failing template (closed period, inactive account) is
    /// reported and the others go on.
    /// </summary>
    /// <param name="asOf">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journals that were posted and the failures.</returns>
    public async Task<RecurringRunResult> RunDueAsync(DateOnly asOf, CancellationToken cancellationToken)
    {
        var due = (await templates.ListAsync(t => t.Status == RecurringStatuses.Active && t.NextRunDate <= asOf, cancellationToken).ConfigureAwait(false))
            .OrderBy(t => t.NextRunDate)
            .ToList();
        var posted = new List<Guid>();
        var failed = new List<RecurringRunFailure>();
        foreach (var template in due)
        {
            try
            {
                while (string.Equals(template.Status, RecurringStatuses.Active, StringComparison.Ordinal) && template.NextRunDate <= asOf)
                {
                    posted.Add((await RunNextAsync(template, asOf, cancellationToken).ConfigureAwait(false)).Entry.Id);
                }
            }
            catch (DomainException exception)
            {
                failed.Add(new RecurringRunFailure(template.Id, exception.Message));
            }
        }

        return new RecurringRunResult(posted, failed);
    }

    private static decimal ParseAmount(string text) =>
        decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : 0m;

    private async Task<RecurringJournal> CreateCoreAsync(RecurringJournalDraft draft, CancellationToken cancellationToken)
    {
        var balance = draft.Lines.Select(l => new BalanceLine(l.DebitAmount, l.CreditAmount, ExchangeRate: null, Currency: null)).ToList();
        if (!JournalPostingService.ValidateBalance(balance))
        {
            throw JournalErrors.Posting("The lines of a recurring journal must balance with positive debit/credit values.");
        }

        await manual.AssertManualLinesAsync(draft.Lines, currency: null, cancellationToken).ConfigureAwait(false);
        var stored = draft.Lines.Select(l => new RecurringJournalLine(
            l.AccountId,
            JournalAmounts.Text(l.DebitAmount),
            JournalAmounts.Text(l.CreditAmount),
            l.Description,
            l.CostCenterId,
            l.ProfitCenterId)).ToList();
        var template = new RecurringJournal(
            draft.Name,
            draft.Description,
            draft.Frequency,
            draft.StartDate,
            draft.EndDate,
            draft.ReverseNextDay,
            RecurringJournal.SerializeLines(stored));
        await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        return template;
    }

    private async Task<PostedJournal> RunNextAsync(RecurringJournal template, DateOnly asOf, CancellationToken cancellationToken)
    {
        if (!string.Equals(template.Status, RecurringStatuses.Active, StringComparison.Ordinal))
        {
            throw JournalErrors.RecurringIsNotActive(template.Name, template.Status);
        }

        var runDate = template.NextRunDate;
        if (runDate > asOf)
        {
            throw JournalErrors.RecurringIsNotDue(template.Name, runDate);
        }

        var templateId = template.Id;
        var existing = (await runs.ListAsync(r => r.RecurringJournalId == templateId && r.RunDate == runDate, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var before = await runs.CountAsync(r => r.RecurringJournalId == templateId, cancellationToken).ConfigureAwait(false);
        PostedJournal run;
        if (existing is null)
        {
            run = await PostAsync(template, runDate, cancellationToken).ConfigureAwait(false);
            await runs.AddAsync(new RecurringJournalRun(templateId, runDate, run.Entry.Id), cancellationToken).ConfigureAwait(false);
            before++;
        }
        else
        {
            var entry = await entries.GetByIdAsync(existing.JournalEntryId, cancellationToken).ConfigureAwait(false) ?? throw JournalErrors.JournalMissing();
            run = new PostedJournal(entry, await posting.LinesOfAsync(entry.Id, cancellationToken).ConfigureAwait(false));
        }

        template.Advance(runDate, before);
        templates.Update(template);
        return run;
    }

    private async Task<PostedJournal> PostAsync(RecurringJournal template, DateOnly runDate, CancellationToken cancellationToken)
    {
        var period = await periods.ForDateAsync(runDate, cancellationToken).ConfigureAwait(false);
        var lines = template.Lines.Select(l => new JournalPostingLine
        {
            AccountId = l.AccountId,
            DebitAmount = ParseAmount(l.DebitAmount),
            CreditAmount = ParseAmount(l.CreditAmount),
            Description = l.Description,
            CostCenterId = l.CostCenterId,
            ProfitCenterId = l.ProfitCenterId,
        }).ToList();
        var day = LedgerDateFormat.Day(runDate);
        var journal = new JournalPostingRequest
        {
            FiscalPeriodId = period.Id,
            PostingDate = runDate,
            DocumentDate = runDate,
            JournalType = JournalTypes.Recurring,
            Description = $"{template.Description} ({day})",
            SourceDocumentType = JournalTypes.RecurringJournalSource,
            SourceDocumentId = template.Id,
            AutoReverseOn = template.ReverseNextDay ? runDate.AddDays(1) : null,
            RecurringJournalId = template.Id,
            Status = JournalStatuses.Posted,
            Lines = lines,
        };
        return await manual.CreateAsync(new ManualJournalRequest(journal, []), cancellationToken).ConfigureAwait(false);
    }
}
