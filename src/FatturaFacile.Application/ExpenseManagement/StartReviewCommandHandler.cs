// <copyright file="StartReviewCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="StartReviewCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="audit">The history.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class StartReviewCommandHandler(
    IRepository<ExpenseReport> reports,
    ExpenseActors actors,
    ExpenseReportAccess access,
    ExpenseAudit audit,
    ExpenseReportPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<StartReviewCommand, ExpenseClaimDto>
{
    /// <inheritdoc/>
    public Task<ExpenseClaimDto> Handle(StartReviewCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseClaimDto> HandleCoreAsync(StartReviewCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        if (!viewer.IsManager)
        {
            throw ExpenseErrors.Forbidden();
        }

        var report = await access.RequireAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        ExpenseReportAccess.EnsureCanMove(report, ExpenseReportStatuses.UnderReview);
        var from = report.Status;
        report.Status = ExpenseReportStatuses.UnderReview;
        reports.Update(report);
        await audit.WriteAsync(report, new ExpenseAuditEntry("review_started", viewer.UserId, from, report.Status), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(report, viewer, cancellationToken).ConfigureAwait(false);
    }
}
