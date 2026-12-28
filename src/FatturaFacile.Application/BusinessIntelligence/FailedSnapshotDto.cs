// <copyright file="FailedSnapshotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A snapshot of a saved query that could not be taken.</summary>
/// <param name="Id">The snapshot.</param>
/// <param name="SourceId">The saved query.</param>
/// <param name="TakenOn">The day.</param>
/// <param name="Error">Why it failed.</param>
public sealed record FailedSnapshotDto(Guid Id, Guid SourceId, DateOnly TakenOn, string? Error);
