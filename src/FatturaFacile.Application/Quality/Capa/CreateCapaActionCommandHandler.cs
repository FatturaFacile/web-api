// <copyright file="CreateCapaActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Handles <see cref="CreateCapaActionCommand"/>.</summary>
/// <param name="book">The actions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCapaActionCommandHandler(CapaBook book, IUnitOfWork unitOfWork) : IRequestHandler<CreateCapaActionCommand, CapaActionDto>
{
    /// <inheritdoc/>
    public Task<CapaActionDto> Handle(CreateCapaActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CapaActionDto> HandleCoreAsync(CreateCapaActionCommand request, CancellationToken cancellationToken)
    {
        QualityNonconformity? record = null;
        if (request.NonconformityId.Value is { } id)
        {
            record = await book.Records.RequireAsync(id, cancellationToken).ConfigureAwait(false);
            if (!QualityVocabulary.OpenStatuses.Contains(record.Status, StringComparer.Ordinal))
            {
                throw QualityErrors.ActionNonconformityClosed(record.Status);
            }
        }

        await book.EnsureAnalysisBelongsAsync(request.RootCauseAnalysisId.Value, record?.Id, cancellationToken).ConfigureAwait(false);
        var action = new QualityCapaAction
        {
            Type = request.Type.Value ?? QualityVocabulary.Corrective,
            Title = request.Title.Value!,
            Description = request.Description.Value,
            OwnerId = request.OwnerId.Value!.Value,
            DueDate = request.DueDate.Value!.Value,
            EffectivenessCheckDueDate = request.EffectivenessCheckDueDate.Value,
            RootCauseAnalysisId = request.RootCauseAnalysisId.Value,
            VerificationCriteria = request.VerificationCriteria.Value,
            VerificationDelayDays = request.VerificationDelayDays.Value,
        };
        await book.OpenAsync(action, record, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(action, cancellationToken).ConfigureAwait(false);
    }
}
