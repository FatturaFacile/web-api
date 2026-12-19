// <copyright file="SaveLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="SaveLineCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="lines">The expense lines.</param>
/// <param name="claims">The mileage claims.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="writer">The line writer.</param>
/// <param name="totals">The report totals.</param>
/// <param name="release">The release of the card statement lines.</param>
/// <param name="audit">The history.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveLineCommandHandler(
    IRepository<ExpenseReport> reports,
    IRepository<ExpenseLine> lines,
    IRepository<ExpenseMileageClaim> claims,
    ExpenseActors actors,
    ExpenseReportAccess access,
    ExpenseLineWriter writer,
    ExpenseReportTotals totals,
    ExpenseCardRelease release,
    ExpenseAudit audit,
    ExpenseReportPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveLineCommand, ExpenseClaimLineDto>
{
    /// <inheritdoc/>
    public Task<ExpenseClaimLineDto> Handle(SaveLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseClaimLineDto> HandleCoreAsync(SaveLineCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var report = await access.RequireEditableAsync(request.ReportId, viewer, cancellationToken).ConfigureAwait(false);
        var line = request.LineId is { } lineId ? await ExistingAsync(report, lineId, cancellationToken).ConfigureAwait(false) : new ExpenseLine();
        var previousTransaction = line.CorporateCardTransactionId;
        await writer.ApplyAsync(report, line, request.Input, cancellationToken).ConfigureAwait(false);
        if (request.LineId is null)
        {
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            lines.Update(line);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await release.SyncAsync([previousTransaction, line.CorporateCardTransactionId], cancellationToken).ConfigureAwait(false);
        await totals.RecalculateAsync(report, cancellationToken).ConfigureAwait(false);
        reports.Update(report);
        await audit.WriteAsync(report, new ExpenseAuditEntry(request.LineId is null ? "line_added" : "line_updated", viewer.UserId, LineId: line.Id), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.LineAsync(line, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ExpenseLine> ExistingAsync(ExpenseReport report, Guid lineId, CancellationToken cancellationToken)
    {
        var line = await lines.GetByIdAsync(lineId, cancellationToken).ConfigureAwait(false);
        if (line is null || line.ExpenseReportId != report.Id)
        {
            throw ExpenseErrors.LineNotFound();
        }

        var isMileage = await claims.AnyAsync(c => c.ExpenseLineId == lineId, cancellationToken).ConfigureAwait(false);
        return isMileage ? throw ExpenseErrors.LineIsMileage() : line;
    }
}
