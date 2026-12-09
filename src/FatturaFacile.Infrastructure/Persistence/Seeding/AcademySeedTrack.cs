// <copyright file="AcademySeedTrack.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// A seeded track.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="Difficulty">The difficulty.</param>
/// <param name="SortOrder">The position.</param>
/// <param name="Translations">The texts by locale and field.</param>
/// <param name="Missions">The missions.</param>
public sealed record AcademySeedTrack(
    string Code,
    string Difficulty,
    int SortOrder,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Translations,
    IReadOnlyList<AcademySeedMission> Missions);
