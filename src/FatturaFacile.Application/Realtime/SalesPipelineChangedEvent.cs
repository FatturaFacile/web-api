// <copyright file="SalesPipelineChangedEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Realtime;

/// <summary>
/// Payload of <see cref="RealtimeEventNames.SalesPipelineChanged"/>.
/// </summary>
/// <param name="OpportunityId">The opportunity that changed.</param>
/// <param name="Change">One of "created", "moved", "reordered", "won", "lost", "noted".</param>
/// <param name="PipelineId">The pipeline of the opportunity, if any.</param>
/// <param name="StageId">The stage of the opportunity, if any.</param>
/// <param name="ActorUserId">The user who made the change, if any.</param>
public sealed record SalesPipelineChangedEvent(Guid OpportunityId, string Change, Guid? PipelineId, Guid? StageId, Guid? ActorUserId);
