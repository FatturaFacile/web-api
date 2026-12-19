// <copyright file="DeleteLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="DeleteLineCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="lines">The expense lines.</param>
/// <param name="claims">The mileage claims.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="totals">The report totals.</param>
/// <param name="release">The release of the card statement lines.</param>
/// <param name="audit">The history.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteLineCommandHandler(
    IRepository<ExpenseReport> reports,
    IRepository<ExpenseLine> lines,
    IRepository<ExpenseMileageClaim> claims,
    ExpenseActors actors,
    ExpenseReportAccess access,
    ExpenseReportTotals totals,
    ExpenseCardRelease release,
    ExpenseAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteLineCommand, ExpenseTotalsDto>
{
    /// <inheritdoc/>
    public Task<ExpenseTotalsDto> Handle(DeleteLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseTotalsDto> HandleCoreAsync(DeleteLineCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var report = await access.RequireEditableAsync(request.ReportId, viewer, cancellationToken).ConfigureAwait(false);
        var line = await lines.GetByIdAsync(request.LineId, cancellationToken).ConfigureAwait(false);
        if (line is null || line.ExpenseReportId != report.Id)
        {
            throw ExpenseErrors.LineNotFound();
        }

        var lineId = line.Id;
        foreach (var claim in await claims.ListAsync(c => c.ExpenseLineId == lineId, cancellationToken).ConfigureAwait(false))
        {
            claims.Remove(claim);
        }

        lines.Remove(line);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await release.SyncAsync([line.CorporateCardTransactionId], cancellationToken).ConfigureAwait(false);
        await totals.RecalculateAsync(report, cancellationToken).ConfigureAwait(false);
        reports.Update(report);
        await audit.WriteAsync(report, new ExpenseAuditEntry("line_removed", viewer.UserId, LineId: lineId), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ExpenseTotalsDto.Of(report);
    }
}
