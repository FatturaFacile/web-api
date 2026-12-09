// <copyright file="AcademyProgressDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Learning;

/// <summary>
/// The progress of the caller on the whole catalogue.
/// </summary>
/// <param name="TotalXp">All experience points.</param>
/// <param name="Badges">The badges earned.</param>
/// <param name="Tracks">The tracks.</param>
public sealed record AcademyProgressDto(int TotalXp, IReadOnlyList<string> Badges, IReadOnlyList<AcademyTrackDto> Tracks);
