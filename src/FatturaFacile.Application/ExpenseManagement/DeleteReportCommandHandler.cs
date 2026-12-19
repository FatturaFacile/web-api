// <copyright file="DeleteReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="DeleteReportCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="lines">The expense lines.</param>
/// <param name="perDiems">The per-diem allowances.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="claims">The mileage claims.</param>
/// <param name="release">The release of the card statement lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteReportCommandHandler(
    IRepository<ExpenseReport> reports,
    IRepository<ExpenseLine> lines,
    IRepository<ExpensePerDiem> perDiems,
    ExpenseActors actors,
    ExpenseReportAccess access,
    IRepository<ExpenseMileageClaim> claims,
    ExpenseCardRelease release,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteReportCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteReportCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var report = await access.RequireAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(report.Status, ExpenseReportStatuses.Draft, StringComparison.Ordinal))
        {
            throw ExpenseErrors.ReportNotEditable();
        }

        var reportId = report.Id;
        var removed = await lines.ListAsync(l => l.ExpenseReportId == reportId, cancellationToken).ConfigureAwait(false);
        foreach (var line in removed)
        {
            lines.Remove(line);
        }

        foreach (var claim in await claims.ListAsync(c => c.ExpenseReportId == reportId, cancellationToken).ConfigureAwait(false))
        {
            claims.Remove(claim);
        }

        foreach (var allowance in await perDiems.ListAsync(p => p.ExpenseReportId == reportId, cancellationToken).ConfigureAwait(false))
        {
            perDiems.Remove(allowance);
        }

        reports.Remove(report);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await release.SyncAsync(removed.Select(l => l.CorporateCardTransactionId), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
