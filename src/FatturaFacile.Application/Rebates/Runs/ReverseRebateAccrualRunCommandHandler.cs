// <copyright file="ReverseRebateAccrualRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Runs;

/// <summary>
/// Handles <see cref="ReverseRebateAccrualRunCommand"/> (Laravel "SupplierAccrualRunService::reverse"). Only the latest posted run can be
/// reversed, and only while none of its accruals is settled or part of a settlement proposal.
/// </summary>
/// <param name="agreements">The agreements, whose optimistic lock the reversal takes.</param>
/// <param name="runs">The accrual runs.</param>
/// <param name="lines">The accrual run lines.</param>
/// <param name="accruals">The accruals.</param>
/// <param name="contributions">The contributions.</param>
/// <param name="ledger">The ledger poster.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReverseRebateAccrualRunCommandHandler(
    IRepository<RebateAgreement> agreements,
    IRepository<RebateAccrualRun> runs,
    IRepository<RebateAccrualLine> lines,
    IRepository<RebateAccrual> accruals,
    IRepository<RebateContribution> contributions,
    IRebateLedgerPoster ledger,
    ITenantCalendar calendar,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ReverseRebateAccrualRunCommand, RebateAccrualRunDto>
{
    /// <inheritdoc/>
    public Task<RebateAccrualRunDto> Handle(ReverseRebateAccrualRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebateAccrualRunDto> HandleCoreAsync(ReverseRebateAccrualRunCommand command, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(command.RunId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.RunNotFound();
        if (!run.IsPosted)
        {
            throw RebateErrors.RunNotPosted();
        }

        var agreementId = run.AgreementId;
        var agreement = await agreements.GetByIdAsync(agreementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.AgreementNotFound();
        var end = run.PeriodEnd;
        if (await runs.AnyAsync(r => r.AgreementId == agreementId && r.Status == RebateAccrualRunStatuses.Posted && r.PeriodEnd > end, cancellationToken).ConfigureAwait(false))
        {
            throw RebateErrors.RunNotLatest();
        }

        var runId = run.Id;
        var booked = await accruals.ListAsync(a => a.AccrualRunId == runId, cancellationToken).ConfigureAwait(false);
        if (booked.Any(a => !a.IsOpen))
        {
            throw RebateErrors.RunAlreadySettled();
        }

        var reason = command.Reason.Value!;
        Guid? reversalId = null;
        if (run.JournalEntryId is { } journalId)
        {
            reversalId = await ledger.ReverseAsync(journalId, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false), reason, cancellationToken).ConfigureAwait(false);
        }

        var accrualIds = booked.Select(a => (Guid?)a.Id).ToList();
        foreach (var contribution in await contributions.ListAsync(c => accrualIds.Contains(c.AccrualId), cancellationToken).ConfigureAwait(false))
        {
            contribution.Release();
            contributions.Update(contribution);
        }

        foreach (var accrual in booked)
        {
            accrual.Reverse();
            accruals.Update(accrual);
        }

        agreement.TakeLock();
        run.Reverse(clock.UtcNow, reason, reversalId);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RebatePresenter.Present(run, await lines.ListAsync(l => l.AccrualRunId == runId, cancellationToken).ConfigureAwait(false));
    }
}
