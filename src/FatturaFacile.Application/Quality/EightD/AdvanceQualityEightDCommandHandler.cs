// <copyright file="AdvanceQualityEightDCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Handles <see cref="AdvanceQualityEightDCommand"/> with the rules of quality maintenance.</summary>
/// <param name="book">The 8D book.</param>
/// <param name="mediator">The mediator.</param>
/// <param name="reports">The reports.</param>
/// <param name="actions">The tasks.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AdvanceQualityEightDCommandHandler(QualityEightDBook book, ISender mediator, IRepository<QmcEightDReport> reports, IRepository<QmcEightDAction> actions, IUnitOfWork unitOfWork)
    : IRequestHandler<AdvanceQualityEightDCommand, QualityEightDDto>
{
    /// <inheritdoc />
    public Task<QualityEightDDto> Handle(AdvanceQualityEightDCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void RecordPrevention(QmcEightDReport report, IReadOnlyList<QmcEightDAction> tasks)
    {
        if (QualityEightDBook.CheckDateOf(report) is null)
        {
            throw QmcErrors.EightDDisciplineIncomplete(7);
        }

        var preventive = tasks
            .Where(x => string.Equals(x.Type, QualityVocabulary.Preventive, StringComparison.Ordinal) && !string.Equals(x.Status, QmcVocabulary.Cancelled, StringComparison.Ordinal))
            .Select(x => new EightDPreventionItem("action", x.Title, string.Equals(x.Status, QualityEightDVocabulary.Done, StringComparison.Ordinal)))
            .ToList();
        if (preventive.Count > 0)
        {
            report.Prevention = EightDJson.Prevention(preventive);
        }
    }

    private async Task<QualityEightDDto> HandleCoreAsync(AdvanceQualityEightDCommand request, CancellationToken cancellationToken)
    {
        var report = await book.Reports.RequireActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await PrepareAsync(report, cancellationToken).ConfigureAwait(false);
        reports.Update(report);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await mediator.Send(new AdvanceEightDReportCommand(request.Id), cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Feeds the shared completeness rules with what the quality screens record, and asks for what they require on top.</summary>
    /// <param name="report">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The discipline lacks what the quality screens require.</exception>
    private async Task PrepareAsync(QmcEightDReport report, CancellationToken cancellationToken)
    {
        var tasks = await book.Reports.ActionsAsync(report.Id, cancellationToken).ConfigureAwait(false);
        if (report.CurrentDiscipline == 4)
        {
            QualityEightDBook.DefaultEscapePoint(report);
        }
        else if (report.CurrentDiscipline == 6)
        {
            RecordEvidence(report, tasks);
        }
        else if (report.CurrentDiscipline == 7)
        {
            RecordPrevention(report, tasks);
        }
    }

    private void RecordEvidence(QmcEightDReport report, IReadOnlyList<QmcEightDAction> tasks)
    {
        var notes = string.IsNullOrWhiteSpace(report.ValidationNotes) ? throw QmcErrors.EightDDisciplineIncomplete(6) : report.ValidationNotes;
        foreach (var task in tasks.Where(x => string.Equals(x.Status, QualityEightDVocabulary.Done, StringComparison.Ordinal)
            && string.Equals(x.Type, QualityVocabulary.Corrective, StringComparison.Ordinal)
            && string.IsNullOrWhiteSpace(x.EvidenceNotes) && x.EvidenceDocumentId is null))
        {
            task.EvidenceNotes = notes;
            actions.Update(task);
        }
    }
}
