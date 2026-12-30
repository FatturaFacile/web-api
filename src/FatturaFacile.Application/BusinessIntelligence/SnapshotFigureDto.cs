// <copyright file="SnapshotFigureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A measure cell of a comparison.</summary>
/// <param name="Snapshot">The figure of the snapshot.</param>
/// <param name="Current">The figure of today.</param>
/// <param name="Change">Today less the snapshot.</param>
public sealed record SnapshotFigureDto(object? Snapshot, object? Current, object? Change);
