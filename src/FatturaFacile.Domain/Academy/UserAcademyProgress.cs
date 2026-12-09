// <copyright file="UserAcademyProgress.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Academy;

/// <summary>
/// The progress of one user on one mission, with the experience points and badge it awarded.
/// </summary>
/// <param name="userId">The learner.</param>
/// <param name="trackId">The track.</param>
/// <param name="missionId">The mission.</param>
/// <param name="startedAt">When it was started.</param>
public sealed class UserAcademyProgress(Guid userId, Guid trackId, Guid missionId, DateTime? startedAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the learner.</summary>
    public Guid UserId { get; } = userId;

    /// <summary>Gets the track.</summary>
    public Guid TrackId { get; } = trackId;

    /// <summary>Gets the mission.</summary>
    public Guid MissionId { get; } = missionId;

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; } = AcademyProgressStatuses.Started;

    /// <summary>Gets the experience points awarded.</summary>
    public int XpAwarded { get; private set; }

    /// <summary>Gets the badge awarded.</summary>
    public string? BadgeCode { get; private set; }

    /// <summary>Gets when the mission was started.</summary>
    public DateTime? StartedAt { get; } = startedAt;

    /// <summary>Gets when the mission was completed.</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Completes the mission.</summary>
    /// <param name="xpAwarded">The experience points.</param>
    /// <param name="badgeCode">The badge.</param>
    /// <param name="completedAt">When it was completed.</param>
    public void Complete(int xpAwarded, string? badgeCode, DateTime completedAt)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(xpAwarded);
        Status = AcademyProgressStatuses.Completed;
        XpAwarded = xpAwarded;
        BadgeCode = badgeCode;
        CompletedAt = completedAt;
    }
}
