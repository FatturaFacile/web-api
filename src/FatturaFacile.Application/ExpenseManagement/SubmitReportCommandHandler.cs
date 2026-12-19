// <copyright file="SubmitReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="SubmitReportCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="lines">The expense lines.</param>
/// <param name="perDiems">The per-diem allowances.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="totals">The report totals.</param>
/// <param name="audit">The history.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class SubmitReportCommandHandler(
    IRepository<ExpenseReport> reports,
    IRepository<ExpenseLine> lines,
    IRepository<ExpensePerDiem> perDiems,
    ExpenseActors actors,
    ExpenseReportAccess access,
    ExpenseReportTotals totals,
    ExpenseAudit audit,
    ExpenseReportPresenter presenter,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
    : IRequestHandler<SubmitReportCommand, ExpenseClaimDto>
{
    /// <inheritdoc/>
    public Task<ExpenseClaimDto> Handle(SubmitReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseClaimDto> HandleCoreAsync(SubmitReportCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var report = await access.RequireAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        ExpenseReportAccess.EnsureCanMove(report, ExpenseReportStatuses.Submitted);
        var reportId = report.Id;
        var rows = await lines.ListAsync(l => l.ExpenseReportId == reportId, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0 && !await perDiems.AnyAsync(p => p.ExpenseReportId == reportId, cancellationToken).ConfigureAwait(false))
        {
            throw ExpenseErrors.ReportEmpty();
        }

        var blocking = rows.Count(ExpenseViolations.HasBlocking);
        if (blocking > 0)
        {
            throw ExpenseErrors.BlockingViolations(blocking);
        }

        await totals.RecalculateAsync(report, cancellationToken).ConfigureAwait(false);
        var from = report.Status;
        report.Status = ExpenseReportStatuses.Submitted;
        report.SubmittedAt = clock.GetUtcNow().UtcDateTime;
        report.RejectionReason = null;
        reports.Update(report);
        await audit.WriteAsync(report, new ExpenseAuditEntry("submitted", viewer.UserId, from, report.Status), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(report, viewer, cancellationToken).ConfigureAwait(false);
    }
}
