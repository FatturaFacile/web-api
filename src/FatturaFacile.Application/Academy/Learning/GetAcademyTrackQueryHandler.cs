// <copyright file="GetAcademyTrackQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using MediatR;

namespace FatturaFacile.Application.Academy.Learning;

/// <summary>
/// Handles <see cref="GetAcademyTrackQuery"/>.
/// </summary>
/// <param name="learner">The caller.</param>
/// <param name="reader">The progress reader.</param>
public sealed class GetAcademyTrackQueryHandler(AcademyLearner learner, AcademyProgressReader reader)
    : IRequestHandler<GetAcademyTrackQuery, AcademyTrackDto>
{
    /// <inheritdoc/>
    public Task<AcademyTrackDto> Handle(GetAcademyTrackQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AcademyTrackDto> HandleCoreAsync(GetAcademyTrackQuery request, CancellationToken cancellationToken)
    {
        var progress = await reader.ReadAsync(learner.RequireTenantId(), learner.RequireUserId(), learner.Locale(request.Locale), cancellationToken).ConfigureAwait(false);
        return progress.Tracks.FirstOrDefault(t => t.Id == request.TrackId) ?? throw AcademyErrors.Track();
    }
}
