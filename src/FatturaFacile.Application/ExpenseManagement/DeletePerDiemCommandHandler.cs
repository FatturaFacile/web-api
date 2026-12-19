// <copyright file="DeletePerDiemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="DeletePerDiemCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="perDiems">The per-diem allowances.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="totals">The report totals.</param>
/// <param name="audit">The history.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePerDiemCommandHandler(
    IRepository<ExpenseReport> reports,
    IRepository<ExpensePerDiem> perDiems,
    ExpenseActors actors,
    ExpenseReportAccess access,
    ExpenseReportTotals totals,
    ExpenseAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePerDiemCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePerDiemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePerDiemCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var report = await access.RequireEditableAsync(request.ReportId, viewer, cancellationToken).ConfigureAwait(false);
        var allowance = await perDiems.GetByIdAsync(request.PerDiemId, cancellationToken).ConfigureAwait(false);
        if (allowance is null || allowance.ExpenseReportId != report.Id)
        {
            throw ExpenseErrors.PerDiemNotFound();
        }

        perDiems.Remove(allowance);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await totals.RecalculateAsync(report, cancellationToken).ConfigureAwait(false);
        reports.Update(report);
        await audit.WriteAsync(report, new ExpenseAuditEntry("per_diem_removed", viewer.UserId), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
