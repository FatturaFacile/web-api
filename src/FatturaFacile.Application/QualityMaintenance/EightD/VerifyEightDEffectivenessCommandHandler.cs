// <copyright file="VerifyEightDEffectivenessCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Handles <see cref="VerifyEightDEffectivenessCommand"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="reports">The reports.</param>
/// <param name="capaActions">The CAPA actions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VerifyEightDEffectivenessCommandHandler(EightDBook book, IRepository<QmcEightDReport> reports, IRepository<QualityCapaAction> capaActions, IUnitOfWork unitOfWork)
    : IRequestHandler<VerifyEightDEffectivenessCommand, EightDDto>
{
    /// <inheritdoc/>
    public Task<EightDDto> Handle(VerifyEightDEffectivenessCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EightDDto> HandleCoreAsync(VerifyEightDEffectivenessCommand request, CancellationToken cancellationToken)
    {
        var report = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var completed = string.Equals(report.Status, QualityVocabulary.Completed, StringComparison.Ordinal);
        if (!completed && !QmcVocabulary.ActiveEightDStatuses.Contains(report.Status, StringComparer.Ordinal))
        {
            throw QmcErrors.EightDNotActive(report.Status);
        }

        var result = request.Result.Value;
        var effective = string.Equals(result, QualityVocabulary.Effective, StringComparison.Ordinal);
        if (completed && !effective)
        {
            throw QmcErrors.EightDClosedCannotReopen();
        }

        if (report.CurrentDiscipline < 6)
        {
            throw QmcErrors.EightDVerifyTooEarly();
        }

        var actions = await book.ActionsAsync(report.Id, cancellationToken).ConfigureAwait(false);
        if (!EightDRules.IsComplete(report, actions, 6))
        {
            throw QmcErrors.EightDDisciplineIncomplete(6);
        }

        await VerifyActionsAsync(actions, request, effective, cancellationToken).ConfigureAwait(false);

        report.EffectivenessVerifiedAt = book.Records.UtcNow;
        report.EffectivenessResult = result;
        report.EffectivenessNotes = request.Notes.Value;
        if (!effective)
        {
            report.CurrentDiscipline = Math.Min(report.CurrentDiscipline, 5);
            report.Status = QmcVocabulary.InProgress;
        }
        else if (completed)
        {
            report.Status = QualityVocabulary.Verified;
        }

        reports.Update(report);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["result"] = result };
        await book.Records.Journal.AuditAsync("QMC_EIGHT_D_EFFECTIVENESS_CHECKED", nameof(QmcEightDReport), report.Id, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }

    private async Task VerifyActionsAsync(IReadOnlyList<QmcEightDAction> actions, VerifyEightDEffectivenessCommand request, bool effective, CancellationToken cancellationToken)
    {
        var mirrored = actions
            .Where(x => x.CapaActionId is not null && string.Equals(x.Status, "done", StringComparison.Ordinal))
            .Select(x => x.CapaActionId!.Value);
        foreach (var id in mirrored)
        {
            var capa = await capaActions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            if (capa is null || !string.Equals(capa.Status, QualityVocabulary.Completed, StringComparison.Ordinal))
            {
                continue;
            }

            capa.EffectivenessResult = request.Result.Value;
            capa.EffectivenessNotes = request.Notes.Value;
            capa.EffectivenessCheckedAt = book.Records.UtcNow;
            capa.EffectivenessCheckedBy = book.Records.UserId;
            var record = await book.Capa.MoveAsync(
                capa,
                [QualityVocabulary.Completed],
                effective ? QualityVocabulary.Verified : QualityVocabulary.Ineffective,
                "QMS_CAPA_EFFECTIVENESS_CHECKED",
                cancellationToken).ConfigureAwait(false);
            if (!effective && record is not null)
            {
                await book.Records.Journal.AdvanceAsync(record, QualityVocabulary.CapaInProgress, [QualityVocabulary.Verification], cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
