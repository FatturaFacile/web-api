// <copyright file="MissionProgressDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;

namespace FatturaFacile.Application.Academy.Missions;

/// <summary>
/// The progress of the caller on a mission.
/// </summary>
/// <param name="MissionId">The mission.</param>
/// <param name="TrackId">The track.</param>
/// <param name="Status">The status.</param>
/// <param name="Completed">Whether it is completed.</param>
/// <param name="XpAwarded">The experience points awarded.</param>
/// <param name="BadgeCode">The badge awarded.</param>
/// <param name="StartedAt">When it was started.</param>
/// <param name="CompletedAt">When it was completed.</param>
public sealed record MissionProgressDto(
    Guid MissionId,
    Guid TrackId,
    string Status,
    bool Completed,
    int XpAwarded,
    string? BadgeCode,
    DateTime? StartedAt,
    DateTime? CompletedAt)
{
    /// <summary>Maps a progress row.</summary>
    /// <param name="progress">The row.</param>
    /// <returns>The DTO.</returns>
    public static MissionProgressDto From(UserAcademyProgress progress)
    {
        ArgumentNullException.ThrowIfNull(progress);
        return new MissionProgressDto(
            progress.MissionId,
            progress.TrackId,
            progress.Status,
            string.Equals(progress.Status, AcademyProgressStatuses.Completed, StringComparison.Ordinal),
            progress.XpAwarded,
            progress.BadgeCode,
            progress.StartedAt,
            progress.CompletedAt);
    }
}
