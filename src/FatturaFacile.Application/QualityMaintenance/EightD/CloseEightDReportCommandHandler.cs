// <copyright file="CloseEightDReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Application.QualityMaintenance.Inspections;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Handles <see cref="CloseEightDReportCommand"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="closer">Closes non-conformities with the rules of the quality module.</param>
/// <param name="approvers">The approver access.</param>
/// <param name="reports">The reports.</param>
/// <param name="ncrDetails">The non-conformity details.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseEightDReportCommandHandler(EightDBook book, NonconformityCloser closer, QmcApproverAccess approvers, IRepository<QmcEightDReport> reports, IRepository<QmcNcrDetail> ncrDetails, IUnitOfWork unitOfWork)
    : IRequestHandler<CloseEightDReportCommand, EightDDto>
{
    /// <inheritdoc/>
    public Task<EightDDto> Handle(CloseEightDReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string SignOff(string? stored, string? recognition, Guid? userId, DateTime at)
    {
        var closure = stored is null ? [] : JsonNode.Parse(stored)!.AsObject();
        if (recognition is not null)
        {
            closure["recognition_notes"] = recognition;
        }

        closure["signed_off_by"] = userId?.ToString();
        closure["signed_off_at"] = at.ToString("O", CultureInfo.InvariantCulture);
        return closure.ToJsonString();
    }

    private async Task<EightDDto> HandleCoreAsync(CloseEightDReportCommand request, CancellationToken cancellationToken)
    {
        await approvers.EnsureCanApproveAsync(cancellationToken).ConfigureAwait(false);
        var report = await book.RequireActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (report.CurrentDiscipline < 8)
        {
            throw QmcErrors.EightDCloseNeedsD8();
        }

        var actions = await book.ActionsAsync(report.Id, cancellationToken).ConfigureAwait(false);
        var incomplete = Enumerable.Range(1, 7).FirstOrDefault(x => !EightDRules.IsComplete(report, actions, x));
        if (incomplete > 0)
        {
            throw QmcErrors.EightDDisciplineIncomplete(incomplete);
        }

        var pending = actions.Count(x => QmcVocabulary.PendingActionStatuses.Contains(x.Status, StringComparer.Ordinal));
        if (pending > 0)
        {
            throw QmcErrors.EightDActionsOpen(pending);
        }

        await CloseNcrsAsync(report, request.ClosureNotes.Value ?? report.Number, cancellationToken).ConfigureAwait(false);

        report.Status = string.Equals(report.EffectivenessResult, QualityVocabulary.Effective, StringComparison.Ordinal) ? QualityVocabulary.Verified : QualityVocabulary.Completed;
        report.ClosedAt = book.Records.UtcNow;
        report.Closure = SignOff(report.Closure, request.RecognitionNotes.Value, book.Records.UserId, book.Records.UtcNow);
        reports.Update(report);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = report.Status };
        await book.Records.Journal.AuditAsync("QMC_EIGHT_D_CLOSED", nameof(QmcEightDReport), report.Id, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }

    private async Task CloseNcrsAsync(QmcEightDReport report, string notes, CancellationToken cancellationToken)
    {
        var linked = await book.LinkedAsync(report.Id, cancellationToken).ConfigureAwait(false);
        foreach (var record in linked.Where(x => QualityVocabulary.OpenStatuses.Contains(x.Status, StringComparer.Ordinal)))
        {
            await closer.CloseAsync(record, notes, cancellationToken).ConfigureAwait(false);
            var ncrId = record.Id;
            foreach (var detail in await ncrDetails.ListAsync(x => x.NcrId == ncrId, cancellationToken).ConfigureAwait(false))
            {
                detail.ExtendedStatus = QualityVocabulary.Closed;
                ncrDetails.Update(detail);
            }
        }
    }
}
