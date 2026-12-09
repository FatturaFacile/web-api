// <copyright file="AcademySeedMission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// A seeded mission.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="Difficulty">The difficulty.</param>
/// <param name="Sequence">The position.</param>
/// <param name="XpReward">The experience points.</param>
/// <param name="BadgeCode">The badge.</param>
/// <param name="VerificationRule">The completion rule.</param>
/// <param name="TourSteps">The spotlight tour.</param>
/// <param name="Translations">The texts by locale and field.</param>
public sealed record AcademySeedMission(
    string Code,
    string Difficulty,
    int Sequence,
    int XpReward,
    string? BadgeCode,
    VerificationRule VerificationRule,
    IReadOnlyList<GuidedTourStep> TourSteps,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Translations);
