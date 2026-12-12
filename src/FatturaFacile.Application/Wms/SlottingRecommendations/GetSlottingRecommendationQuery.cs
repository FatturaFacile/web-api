// <copyright file="GetSlottingRecommendationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// Gets a slotting recommendation ("GET /api/v1/wms/slotting-recommendations/{id}").
/// </summary>
/// <param name="RecommendationId">The recommendation.</param>
public sealed record GetSlottingRecommendationQuery(Guid RecommendationId) : IQuery<SlottingRecommendationDto>;
