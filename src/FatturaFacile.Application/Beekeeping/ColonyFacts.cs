// <copyright file="ColonyFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The facts of a colony the automated alerts are computed from.
/// </summary>
/// <param name="BroodFrames">The brood frames.</param>
/// <param name="SupersCount">The honey supers on the hive.</param>
/// <param name="StrengthScore">The strength score.</param>
/// <param name="QueenStatus">The queen status.</param>
/// <param name="QueenYear">The year the queen was born.</param>
public sealed record ColonyFacts(int BroodFrames, int SupersCount, int? StrengthScore, string? QueenStatus, int? QueenYear)
{
    /// <summary>Gets the swarm cells left after the destroyed ones.</summary>
    public int SwarmCellsLeft { get; init; }

    /// <summary>Gets a value indicating whether an inspection found neither eggs, larvae nor the queen.</summary>
    public bool NoBroodNorQueen { get; init; }
}
