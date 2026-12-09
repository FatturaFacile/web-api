// <copyright file="AcademyTrackDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Learning;

/// <summary>
/// A learning track with the progress of the caller.
/// </summary>
/// <param name="Id">The track.</param>
/// <param name="Code">The code.</param>
/// <param name="Difficulty">The difficulty.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="MissionsTotal">The number of missions.</param>
/// <param name="MissionsCompleted">The completed missions.</param>
/// <param name="CompletionPercent">The completion, rounded down.</param>
/// <param name="XpEarned">The experience points earned.</param>
/// <param name="CertificateCode">The certificate of the caller, when issued.</param>
/// <param name="Missions">The missions in order.</param>
public sealed record AcademyTrackDto(
    Guid Id,
    string Code,
    string Difficulty,
    string Title,
    string Description,
    int MissionsTotal,
    int MissionsCompleted,
    int CompletionPercent,
    int XpEarned,
    string? CertificateCode,
    IReadOnlyList<AcademyMissionDto> Missions);
