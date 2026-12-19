// <copyright file="DeleteMileageClaimCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="DeleteMileageClaimCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="lines">The expense lines.</param>
/// <param name="claims">The mileage claims.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="totals">The report totals.</param>
/// <param name="audit">The history.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteMileageClaimCommandHandler(
    IRepository<ExpenseReport> reports,
    IRepository<ExpenseLine> lines,
    IRepository<ExpenseMileageClaim> claims,
    ExpenseActors actors,
    ExpenseReportAccess access,
    ExpenseReportTotals totals,
    ExpenseAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteMileageClaimCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteMileageClaimCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteMileageClaimCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var report = await access.RequireEditableAsync(request.ReportId, viewer, cancellationToken).ConfigureAwait(false);
        var claim = await claims.GetByIdAsync(request.ClaimId, cancellationToken).ConfigureAwait(false);
        if (claim is null || claim.ExpenseReportId != report.Id)
        {
            throw ExpenseErrors.MileageClaimNotFound();
        }

        if (await lines.GetByIdAsync(claim.ExpenseLineId, cancellationToken).ConfigureAwait(false) is { } line)
        {
            lines.Remove(line);
        }

        claims.Remove(claim);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await totals.RecalculateAsync(report, cancellationToken).ConfigureAwait(false);
        reports.Update(report);
        await audit.WriteAsync(report, new ExpenseAuditEntry("mileage_removed", viewer.UserId, LineId: claim.ExpenseLineId), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
