// <copyright file="CreateRebateAccrualRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Accruals;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Runs;

/// <summary>
/// Handles <see cref="CreateRebateAccrualRunCommand"/> (Laravel "SupplierAccrualRunService::run"). Idempotent: a period already covered by
/// a posted run returns that run. Periods lock in order: a run cannot end before the end of the latest posted run. A new run takes the
/// optimistic lock of the agreement, so two simultaneous runs cannot both be saved.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="runs">The accrual runs.</param>
/// <param name="lines">The accrual run lines.</param>
/// <param name="service">The accrual service.</param>
/// <param name="volumes">The volume reader, which lists the qualifying invoices.</param>
/// <param name="ledger">The ledger poster.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRebateAccrualRunCommandHandler(
    IRepository<RebateAgreement> agreements,
    IRepository<RebateAccrualRun> runs,
    IRepository<RebateAccrualLine> lines,
    RebateAccrualService service,
    RebateVolumeReader volumes,
    IRebateLedgerPoster ledger,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateRebateAccrualRunCommand, RebateAccrualRunDto>
{
    /// <inheritdoc/>
    public Task<RebateAccrualRunDto> Handle(CreateRebateAccrualRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebateAccrualRunDto> HandleCoreAsync(CreateRebateAccrualRunCommand command, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(command.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.AgreementNotFound();
        if (!agreement.IsPurchase)
        {
            throw RebateErrors.RunPurchaseOnly();
        }

        var requestedEnd = command.PeriodEnd.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var (start, end) = RebateRunPeriods.For(agreement, requestedEnd, command.PeriodStart.Value);
        var id = agreement.Id;
        var posted = (await runs.ListAsync(r => r.AgreementId == id && r.Status == RebateAccrualRunStatuses.Posted, cancellationToken).ConfigureAwait(false)).OrderByDescending(r => r.PeriodEnd).ToList();
        var existing = posted.Find(r => r.PeriodEnd == end);
        if (existing is not null)
        {
            return RebatePresenter.Present(existing, await lines.ListAsync(l => l.AccrualRunId == existing.Id, cancellationToken).ConfigureAwait(false));
        }

        if (posted.Count > 0 && end <= posted[0].PeriodEnd)
        {
            throw RebateErrors.RunPeriodLocked(posted[0].PeriodEnd);
        }

        agreement.TakeLock();
        var run = new RebateAccrualRun(agreement.Id, start, end);
        run.AssignTenant(agreement.TenantId);
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        var result = await service.CalculateAsync(agreement, end, run.Id, cancellationToken).ConfigureAwait(false);
        Guid? journalId = null;
        if (result.Accrual is not null && agreement.AccrualAccountId is not null && agreement.IncomeAccountId is not null)
        {
            journalId = await ledger.PostAccrualAsync(run, agreement, result.Delta, cancellationToken).ConfigureAwait(false);
            result.Accrual.LinkJournalEntry(journalId);
        }

        run.Record(result.BaseAmount, result.CumulativeRebate, result.Delta, journalId);
        var attributed = new List<RebateAccrualLine>();
        foreach (var invoice in await volumes.QualifyingInvoicesAsync(agreement, end, cancellationToken).ConfigureAwait(false))
        {
            var line = new RebateAccrualLine(run.Id, invoice.Id, invoice.InvoiceNumber, invoice.DocumentType, invoice.Date, invoice.IsCreditNote ? -invoice.TotalNet : invoice.TotalNet);
            line.AssignTenant(agreement.TenantId);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            attributed.Add(line);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RebatePresenter.Present(run, attributed);
    }
}
