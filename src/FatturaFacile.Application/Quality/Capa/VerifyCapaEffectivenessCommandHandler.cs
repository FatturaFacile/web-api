// <copyright file="VerifyCapaEffectivenessCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Handles <see cref="VerifyCapaEffectivenessCommand"/>.</summary>
/// <param name="book">The actions.</param>
/// <param name="translator">The translator.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VerifyCapaEffectivenessCommandHandler(CapaBook book, ITranslator translator, IUnitOfWork unitOfWork)
    : IRequestHandler<VerifyCapaEffectivenessCommand, CapaActionDto>
{
    /// <inheritdoc/>
    public Task<CapaActionDto> Handle(VerifyCapaEffectivenessCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CapaActionDto> HandleCoreAsync(VerifyCapaEffectivenessCommand request, CancellationToken cancellationToken)
    {
        var action = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var effective = string.Equals(request.Result.Value, QualityVocabulary.Effective, StringComparison.Ordinal);
        action.EffectivenessResult = request.Result.Value;
        action.EffectivenessNotes = request.Notes.Value;
        action.EffectivenessCheckedAt = book.Records.UtcNow;
        action.EffectivenessCheckedBy = book.Records.UserId;
        var record = await book.MoveAsync(
            action,
            [QualityVocabulary.Completed],
            effective ? QualityVocabulary.Verified : QualityVocabulary.Ineffective,
            "QMS_CAPA_EFFECTIVENESS_CHECKED",
            cancellationToken).ConfigureAwait(false);

        if (!effective)
        {
            await HandleIneffectiveAsync(action, record, request, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(action, cancellationToken).ConfigureAwait(false);
    }

    private async Task HandleIneffectiveAsync(QualityCapaAction action, QualityNonconformity? record, VerifyCapaEffectivenessCommand request, CancellationToken cancellationToken)
    {
        if (record is not null)
        {
            await book.Records.Journal.AdvanceAsync(record, QualityVocabulary.CapaInProgress, [QualityVocabulary.Verification], cancellationToken).ConfigureAwait(false);
        }

        var closed = (record is not null) && !QualityVocabulary.OpenStatuses.Contains(record.Status, StringComparer.Ordinal);
        if (request.RaiseFollowUp.Value != true || closed)
        {
            return;
        }

        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["title"] = action.Title };
        var title = await translator.TranslateAsync("quality.follow_up_title", locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? ("Follow-up: " + action.Title);
        var today = await book.Records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var followUp = new QualityCapaAction
        {
            Type = action.Type,
            Title = title.Length > 190 ? title[..190] : title,
            Description = action.EffectivenessNotes,
            OwnerId = action.OwnerId,
            DueDate = request.FollowUpDueDate.Value ?? today.AddDays(CapaBook.FollowUpDays),
            RootCauseAnalysisId = action.RootCauseAnalysisId,
            FollowUpOfId = action.Id,
            VerificationCriteria = action.VerificationCriteria,
            VerificationDelayDays = action.VerificationDelayDays,
        };
        await book.OpenAsync(followUp, record, cancellationToken).ConfigureAwait(false);
    }
}
