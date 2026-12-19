// <copyright file="ConfirmReimbursementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="ConfirmReimbursementCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="audit">The history.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class ConfirmReimbursementCommandHandler(
    IRepository<ExpenseReport> reports,
    ExpenseActors actors,
    ExpenseReportAccess access,
    ExpenseAudit audit,
    ExpenseReportPresenter presenter,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
    : IRequestHandler<ConfirmReimbursementCommand, ExpenseClaimDto>
{
    /// <inheritdoc/>
    public Task<ExpenseClaimDto> Handle(ConfirmReimbursementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseClaimDto> HandleCoreAsync(ConfirmReimbursementCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        if (!viewer.IsFinance)
        {
            throw ExpenseErrors.Forbidden();
        }

        var report = await access.RequireAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        if (string.Equals(report.Status, ExpenseReportStatuses.Approved, StringComparison.Ordinal))
        {
            await ExpenseSettlement.PostAsync(report, viewer.UserId, now, audit, cancellationToken).ConfigureAwait(false);
        }

        ExpenseReportAccess.EnsureCanMove(report, ExpenseReportStatuses.Reimbursed);
        var from = report.Status;
        report.Status = ExpenseReportStatuses.Reimbursed;
        report.ReimbursedAt = now;
        reports.Update(report);
        await audit.WriteAsync(report, new ExpenseAuditEntry("reimbursed", viewer.UserId, from, report.Status), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(report, viewer, cancellationToken).ConfigureAwait(false);
    }
}
