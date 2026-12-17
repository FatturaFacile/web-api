// <copyright file="CancelEightDReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Handles <see cref="CancelEightDReportCommand"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="reports">The reports.</param>
/// <param name="actions">The 8D actions.</param>
/// <param name="capaActions">The CAPA actions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelEightDReportCommandHandler(EightDBook book, IRepository<QmcEightDReport> reports, IRepository<QmcEightDAction> actions, IRepository<QualityCapaAction> capaActions, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelEightDReportCommand, EightDDto>
{
    /// <inheritdoc/>
    public Task<EightDDto> Handle(CancelEightDReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EightDDto> HandleCoreAsync(CancelEightDReportCommand request, CancellationToken cancellationToken)
    {
        var report = await book.RequireActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await book.ActionsAsync(report.Id, cancellationToken).ConfigureAwait(false);
        foreach (var action in rows.Where(x => QmcVocabulary.PendingActionStatuses.Contains(x.Status, StringComparer.Ordinal)))
        {
            await CancelMirrorAsync(action.CapaActionId, cancellationToken).ConfigureAwait(false);
            action.Status = QmcVocabulary.Cancelled;
            actions.Update(action);
        }

        report.Status = QmcVocabulary.Cancelled;
        report.CancelledAt = book.Records.UtcNow;
        report.CancelReason = request.Reason.Value;
        reports.Update(report);
        await book.Records.Journal.AuditAsync("QMC_EIGHT_D_CANCELLED", nameof(QmcEightDReport), report.Id, new Dictionary<string, object?>(StringComparer.Ordinal), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }

    private async Task CancelMirrorAsync(Guid? capaActionId, CancellationToken cancellationToken)
    {
        if (capaActionId is not { } id)
        {
            return;
        }

        var capa = await capaActions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (capa is null || QualityVocabulary.SettledActionStatuses.Contains(capa.Status, StringComparer.Ordinal))
        {
            return;
        }

        _ = await book.Capa.MoveAsync(capa, [capa.Status], QmcVocabulary.Cancelled, "QMS_CAPA_CANCELLED", cancellationToken).ConfigureAwait(false);
    }
}
