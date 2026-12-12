// <copyright file="GetSlottingRecommendationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// Handles <see cref="GetSlottingRecommendationQuery"/> (Laravel "SlottingRecommendationController::show").
/// </summary>
/// <param name="recommendations">The slotting recommendations.</param>
/// <param name="reader">The recommendation presenter.</param>
public sealed class GetSlottingRecommendationQueryHandler(IRepository<SlottingRecommendation> recommendations, SlottingRecommendationReader reader)
    : IRequestHandler<GetSlottingRecommendationQuery, SlottingRecommendationDto>
{
    /// <inheritdoc/>
    public Task<SlottingRecommendationDto> Handle(GetSlottingRecommendationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SlottingRecommendationDto> HandleCoreAsync(GetSlottingRecommendationQuery request, CancellationToken cancellationToken)
    {
        var recommendation = await recommendations.GetByIdAsync(request.RecommendationId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.SlottingRecommendationNotFound();
        return (await reader.PresentAsync([recommendation], cancellationToken).ConfigureAwait(false))[0];
    }
}
