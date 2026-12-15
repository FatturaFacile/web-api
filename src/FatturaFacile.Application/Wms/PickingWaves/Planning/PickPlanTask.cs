// <copyright file="PickPlanTask.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves.Planning;

/// <summary>A planned pick task.</summary>
/// <param name="ZoneId">The zone of a zone task.</param>
/// <param name="HandoffSequence">The position in the hand-off chain.</param>
/// <param name="DistanceMeters">The routed walk.</param>
/// <param name="Lines">The stops in walking order.</param>
public sealed record PickPlanTask(Guid? ZoneId, int HandoffSequence, decimal DistanceMeters, IReadOnlyList<PickPlanLine> Lines);
