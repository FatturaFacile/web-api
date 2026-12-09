// <copyright file="ListAcademyTracksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using MediatR;

namespace FatturaFacile.Application.Academy.Learning;

/// <summary>
/// Handles <see cref="ListAcademyTracksQuery"/>.
/// </summary>
/// <param name="learner">The caller.</param>
/// <param name="reader">The progress reader.</param>
public sealed class ListAcademyTracksQueryHandler(AcademyLearner learner, AcademyProgressReader reader)
    : IRequestHandler<ListAcademyTracksQuery, IReadOnlyList<AcademyTrackDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AcademyTrackDto>> Handle(ListAcademyTracksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AcademyTrackDto>> HandleCoreAsync(ListAcademyTracksQuery request, CancellationToken cancellationToken)
    {
        var progress = await reader.ReadAsync(learner.RequireTenantId(), learner.RequireUserId(), learner.Locale(request.Locale), cancellationToken).ConfigureAwait(false);
        return progress.Tracks;
    }
}
