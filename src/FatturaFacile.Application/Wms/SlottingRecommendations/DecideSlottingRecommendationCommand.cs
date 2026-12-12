// <copyright file="DecideSlottingRecommendationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// Accepts or rejects a pending slotting recommendation ("POST /api/v1/wms/slotting-recommendations/{id}/accept|reject").
/// </summary>
/// <param name="RecommendationId">The recommendation.</param>
/// <param name="Decision">The decision.</param>
public sealed record DecideSlottingRecommendationCommand(Guid RecommendationId, SlottingDecision Decision) : ICommand<SlottingRecommendationDto>, ITransactionalRequest;
