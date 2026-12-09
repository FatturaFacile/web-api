// <copyright file="GetSizeRecommendationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AdventureParks;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// Handles <see cref="GetSizeRecommendationQuery"/>.
/// </summary>
public sealed class GetSizeRecommendationQueryHandler : IRequestHandler<GetSizeRecommendationQuery, SizeRecommendationDto>
{
    /// <inheritdoc/>
    public Task<SizeRecommendationDto> Handle(GetSizeRecommendationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var height = decimal.Parse(request.HeightCm!, NumberStyles.Float, CultureInfo.InvariantCulture);
        var weight = decimal.Parse(request.WeightKg!, NumberStyles.Float, CultureInfo.InvariantCulture);
        return Task.FromResult(new SizeRecommendationDto(SizeRecommender.Recommend(height, weight)));
    }
}
