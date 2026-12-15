// <copyright file="PickingWaveTaskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>A pick task of a wave.</summary>
/// <param name="Id">The task.</param>
/// <param name="ZoneId">The zone.</param>
/// <param name="HandoffSequence">The position in the hand-off chain.</param>
/// <param name="AssignedUserId">The operator.</param>
/// <param name="Status">The status.</param>
/// <param name="TotalLines">The number of stops.</param>
/// <param name="EstimatedWalkDistanceMeters">The routed walk.</param>
/// <param name="Lines">The stops in walking order.</param>
public sealed record PickingWaveTaskDto(Guid Id, Guid? ZoneId, int HandoffSequence, Guid? AssignedUserId, string Status, int TotalLines, decimal EstimatedWalkDistanceMeters, IReadOnlyList<PickingWaveLineDto> Lines);
