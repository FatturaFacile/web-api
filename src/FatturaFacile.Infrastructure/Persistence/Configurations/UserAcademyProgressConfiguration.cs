// <copyright file="UserAcademyProgressConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="UserAcademyProgress"/> to the Laravel table "academy_user_progress".
/// </summary>
public sealed class UserAcademyProgressConfiguration : IEntityTypeConfiguration<UserAcademyProgress>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<UserAcademyProgress> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("academy_user_progress");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.TrackId);
        _ = builder.Property(e => e.MissionId);
        _ = builder.Property(e => e.Status).HasMaxLength(AcademyProgressStatuses.MaxLength).IsRequired();
        _ = builder.Property(e => e.XpAwarded);
        _ = builder.Property(e => e.BadgeCode).HasMaxLength(InteractiveMission.CodeMaxLength);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AcademyLearningTrack>().WithMany().HasForeignKey(e => e.TrackId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<InteractiveMission>().WithMany().HasForeignKey(e => e.MissionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.MissionId }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
