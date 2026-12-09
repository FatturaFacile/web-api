// <copyright file="AcademyMissionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Learning;

/// <summary>
/// A mission with the state of the caller.
/// </summary>
/// <param name="Id">The mission.</param>
/// <param name="Code">The code.</param>
/// <param name="Sequence">The position in the track.</param>
/// <param name="Difficulty">The difficulty.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="XpReward">The experience points.</param>
/// <param name="BadgeCode">The badge.</param>
/// <param name="RequiresSandbox">Whether a sandbox tenant is needed.</param>
/// <param name="Status">The state of the caller.</param>
/// <param name="TourSteps">The spotlight tour.</param>
public sealed record AcademyMissionDto(
    Guid Id,
    string Code,
    int Sequence,
    string Difficulty,
    string Title,
    string Description,
    int XpReward,
    string? BadgeCode,
    bool RequiresSandbox,
    string Status,
    IReadOnlyList<AcademyTourStepDto> TourSteps);
