// <copyright file="CancelReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="CancelReportCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="audit">The history.</param>
/// <param name="release">The release of the card statement lines.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CancelReportCommandHandler(
    IRepository<ExpenseReport> reports,
    ExpenseActors actors,
    ExpenseReportAccess access,
    ExpenseAudit audit,
    ExpenseCardRelease release,
    ExpenseReportPresenter presenter,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
    : IRequestHandler<CancelReportCommand, ExpenseClaimDto>
{
    /// <inheritdoc/>
    public Task<ExpenseClaimDto> Handle(CancelReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseClaimDto> HandleCoreAsync(CancelReportCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var report = await access.RequireAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        ExpenseReportAccess.EnsureCanMove(report, ExpenseReportStatuses.Cancelled);
        var from = report.Status;
        report.Status = ExpenseReportStatuses.Cancelled;
        report.CancelledAt = clock.GetUtcNow().UtcDateTime;
        reports.Update(report);
        await release.ReleaseReportAsync(report, viewer.UserId, cancellationToken).ConfigureAwait(false);
        await audit.WriteAsync(report, new ExpenseAuditEntry("cancelled", viewer.UserId, from, report.Status), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(report, viewer, cancellationToken).ConfigureAwait(false);
    }
}
