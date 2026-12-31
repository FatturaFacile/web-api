// <copyright file="CorporateIntercompanyLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Books and reverses the journal entries of an intercompany operation in the books of each company.</summary>
/// <param name="posting">The journal posting service.</param>
/// <param name="periods">The fiscal periods.</param>
/// <param name="entries">The journal entries.</param>
/// <param name="locks">The period locks.</param>
/// <param name="scope">The company scope.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="actor">The acting user.</param>
public sealed class CorporateIntercompanyLedger(
    JournalPostingService posting,
    IRepository<FiscalPeriod> periods,
    IRepository<JournalEntry> entries,
    PeriodLockChecker locks,
    CorporateCompanyScope scope,
    IUnitOfWork unitOfWork,
    ClosingActor actor)
{
    /// <summary>Gets today (UTC).</summary>
    public DateOnly Today => DateOnly.FromDateTime(actor.UtcNow);

    /// <summary>Books the entry of an invoice in the books of its company and saves it.</summary>
    /// <param name="invoice">The invoice document.</param>
    /// <param name="description">The description.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    /// <exception cref="Exceptions.RequestValidationException">No open period of the company covers the date, or the entry is refused.</exception>
    public Task<Guid> PostAsync(CorporateIntercompanyDocument invoice, string description, IReadOnlyList<JournalPostingLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(lines);
        return scope.RunAsync(invoice.CompanyId, () => PostCoreAsync(invoice, description, lines, cancellationToken));
    }

    /// <summary>Reverses an entry of a company and saves it; an entry that is not posted any more is left alone.</summary>
    /// <param name="companyId">The company.</param>
    /// <param name="entryId">The entry.</param>
    /// <param name="date">The date of the reversal.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether an entry was reversed.</returns>
    public Task<bool> ReverseAsync(Guid companyId, Guid entryId, DateOnly date, string reason, CancellationToken cancellationToken) =>
        scope.RunAsync(companyId, () => ReverseCoreAsync(companyId, entryId, date, reason, cancellationToken));

    private async Task<Guid> PostCoreAsync(CorporateIntercompanyDocument invoice, string description, IReadOnlyList<JournalPostingLine> lines, CancellationToken cancellationToken)
    {
        var date = invoice.DocumentDate;
        var period = await PeriodAsync(invoice.CompanyId, date, cancellationToken).ConfigureAwait(false);
        var written = await posting.CreateAndPostAsync(
            new JournalPostingRequest
            {
                FiscalPeriodId = period.Id,
                PostingDate = date,
                DocumentDate = date,
                Description = description + " (" + invoice.DocumentNumber + ")",
                SourceDocumentType = CorporateIntercompanyVocabulary.JournalSource,
                SourceDocumentId = invoice.Id,
                DocumentNumber = invoice.DocumentNumber,
                EntryNumber = "JE-" + invoice.DocumentNumber,
                Lines = lines,
            },
            actor.Id,
            cancellationToken).ConfigureAwait(false);
        written.Entry.AssignCompany(invoice.CompanyId);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return written.Entry.Id;
    }

    /// <summary>The own periods of the company win over the shared ones; there is no fallback to another date.</summary>
    /// <param name="companyId">The company.</param>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open period.</returns>
    /// <exception cref="Exceptions.RequestValidationException">No period covers the date.</exception>
    /// <exception cref="Exceptions.PeriodLockedException">The period is closed or locked.</exception>
    private async Task<FiscalPeriod> PeriodAsync(Guid companyId, DateOnly date, CancellationToken cancellationToken)
    {
        var found = await periods.ListAsync(p => p.StartDate <= date && p.EndDate >= date, cancellationToken).ConfigureAwait(false);
        var candidates = found.Where(p => p.CompanyId == companyId).ToList();
        if (candidates.Count == 0)
        {
            candidates = [.. found.Where(p => p.CompanyId == null)];
        }

        if (candidates.Count == 0)
        {
            throw JournalErrors.NoPeriodForDate(date);
        }

        foreach (var period in candidates.OrderBy(p => p.PeriodNumber))
        {
            if (string.Equals(period.Status, FiscalPeriodStatuses.Open, StringComparison.Ordinal)
                && !await locks.IsLockedAsync(period, PeriodLockChecker.GeneralLedger, cancellationToken).ConfigureAwait(false))
            {
                return period;
            }
        }

        throw JournalErrors.PeriodClosed(candidates[0].PeriodName, date);
    }

    private async Task<bool> ReverseCoreAsync(Guid companyId, Guid entryId, DateOnly date, string reason, CancellationToken cancellationToken)
    {
        var entry = await entries.GetByIdAsync(entryId, cancellationToken).ConfigureAwait(false);
        if (entry is not { IsPosted: true })
        {
            return false;
        }

        var written = await posting.ReverseAsync(entryId, date, reason, actor.Id, cancellationToken).ConfigureAwait(false);
        written.Entry.AssignCompany(companyId);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
