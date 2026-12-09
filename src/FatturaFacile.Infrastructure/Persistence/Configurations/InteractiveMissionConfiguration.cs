// <copyright file="InteractiveMissionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InteractiveMission"/> to the Laravel table "academy_interactive_missions".
/// </summary>
public sealed class InteractiveMissionConfiguration : IEntityTypeConfiguration<InteractiveMission>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InteractiveMission> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("academy_interactive_missions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TrackId);
        _ = builder.Property(e => e.Code).HasMaxLength(InteractiveMission.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Difficulty).HasMaxLength(AcademyDifficulties.MaxLength).IsRequired();
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.XpReward);
        _ = builder.Property(e => e.BadgeCode).HasMaxLength(InteractiveMission.CodeMaxLength);
        _ = builder.Property(e => e.VerificationRuleJson).HasAcademyJsonConversion().IsRequired();
        _ = builder.Property(e => e.TourStepsJson).HasAcademyJsonConversion();
        _ = builder.Property(e => e.TranslationsJson).HasAcademyJsonConversion().IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AcademyLearningTrack>().WithMany().HasForeignKey(e => e.TrackId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        _ = builder.HasIndex(e => new { e.TrackId, e.Sequence });
    }
}
