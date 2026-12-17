// <copyright file="ScheduleCapaVerificationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Handles <see cref="ScheduleCapaVerificationCommand"/>.</summary>
/// <param name="book">The actions.</param>
/// <param name="actions">The action repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ScheduleCapaVerificationCommandHandler(CapaBook book, IRepository<QualityCapaAction> actions, IUnitOfWork unitOfWork)
    : IRequestHandler<ScheduleCapaVerificationCommand, CapaActionDto>
{
    /// <inheritdoc/>
    public Task<CapaActionDto> Handle(ScheduleCapaVerificationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CapaActionDto> HandleCoreAsync(ScheduleCapaVerificationCommand request, CancellationToken cancellationToken)
    {
        var action = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!QualityVocabulary.PendingActionStatuses.Contains(action.Status, StringComparer.Ordinal)
            && !string.Equals(action.Status, QualityVocabulary.Completed, StringComparison.Ordinal))
        {
            throw QualityErrors.ActionLocked(action.Status);
        }

        var start = action.CompletedAt is { } completed
            ? DateOnly.FromDateTime(completed)
            : await book.Records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var due = request.EffectivenessCheckDueDate.Value ?? start.AddDays(request.VerificationDelayDays.Value!.Value);

        action.EffectivenessCheckDueDate = due;
        action.VerificationDelayDays ??= request.VerificationDelayDays.Value;
        action.VerificationCriteria = request.VerificationCriteria.Value ?? action.VerificationCriteria;
        actions.Update(action);

        var day = due.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["due"] = day };
        await book.Records.Journal.AuditAsync("QMS_CAPA_VERIFICATION_SCHEDULED", nameof(QualityCapaAction), action.Id, details, cancellationToken).ConfigureAwait(false);
        if (await book.RecordOfAsync(action, cancellationToken).ConfigureAwait(false) is { } record)
        {
            var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["capa_action_id"] = action.Id, ["due"] = day };
            await book.Records.Journal.LogAsync(record, "verification_scheduled", payload, from: null, to: null, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(action, cancellationToken).ConfigureAwait(false);
    }
}
