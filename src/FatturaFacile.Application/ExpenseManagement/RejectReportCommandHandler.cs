// <copyright file="RejectReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="RejectReportCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="audit">The history.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectReportCommandHandler(
    IRepository<ExpenseReport> reports,
    ExpenseActors actors,
    ExpenseReportAccess access,
    ExpenseAudit audit,
    ExpenseReportPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RejectReportCommand, ExpenseClaimDto>
{
    /// <inheritdoc/>
    public Task<ExpenseClaimDto> Handle(RejectReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseClaimDto> HandleCoreAsync(RejectReportCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        if (!viewer.IsManager)
        {
            throw ExpenseErrors.Forbidden();
        }

        var report = await access.RequireAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        ExpenseReportAccess.EnsureCanMove(report, ExpenseReportStatuses.Rejected);
        var from = report.Status;
        var reason = request.Reason!.Trim();
        report.Status = ExpenseReportStatuses.Rejected;
        report.RejectionReason = reason;
        report.ApprovedAmount = 0m;
        report.ApprovedBy = null;
        report.ApprovedAt = null;
        reports.Update(report);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = reason };
        if (!string.IsNullOrWhiteSpace(request.Comment))
        {
            payload["comment"] = request.Comment.Trim();
        }

        await audit.WriteAsync(report, new ExpenseAuditEntry("rejected", viewer.UserId, from, report.Status, payload), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(report, viewer, cancellationToken).ConfigureAwait(false);
    }
}
