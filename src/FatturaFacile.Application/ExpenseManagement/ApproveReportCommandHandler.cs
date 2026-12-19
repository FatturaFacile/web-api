// <copyright file="ApproveReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="ApproveReportCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="audit">The history.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class ApproveReportCommandHandler(
    IRepository<ExpenseReport> reports,
    ExpenseActors actors,
    ExpenseReportAccess access,
    ExpenseAudit audit,
    ExpenseReportPresenter presenter,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
    : IRequestHandler<ApproveReportCommand, ExpenseClaimDto>
{
    /// <inheritdoc/>
    public Task<ExpenseClaimDto> Handle(ApproveReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseClaimDto> HandleCoreAsync(ApproveReportCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        if (!viewer.IsManager)
        {
            throw ExpenseErrors.Forbidden();
        }

        var report = await access.RequireAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        ExpenseReportAccess.EnsureCanMove(report, ExpenseReportStatuses.Approved);
        var amount = ExpenseMoney.Round(request.ApprovedAmount ?? report.ReimbursableAmount);
        if (amount > report.TotalAmount)
        {
            throw ExpenseErrors.ApprovedAmountExceedsTotal(ExpenseMoney.Text(report.TotalAmount));
        }

        var from = report.Status;
        report.Status = ExpenseReportStatuses.Approved;
        report.ApprovedAmount = amount;
        report.ApprovedBy = viewer.UserId;
        report.ApprovedAt = clock.GetUtcNow().UtcDateTime;
        report.RejectionReason = null;
        reports.Update(report);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["approved_amount"] = ExpenseMoney.Text(amount) };
        if (!string.IsNullOrWhiteSpace(request.Comment))
        {
            payload["comment"] = request.Comment.Trim();
        }

        await audit.WriteAsync(report, new ExpenseAuditEntry("approved", viewer.UserId, from, report.Status, payload), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(report, viewer, cancellationToken).ConfigureAwait(false);
    }
}
