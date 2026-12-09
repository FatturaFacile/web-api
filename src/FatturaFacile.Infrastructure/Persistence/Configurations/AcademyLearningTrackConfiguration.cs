// <copyright file="AcademyLearningTrackConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AcademyLearningTrack"/> to the Laravel table "academy_learning_tracks".
/// </summary>
public sealed class AcademyLearningTrackConfiguration : IEntityTypeConfiguration<AcademyLearningTrack>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AcademyLearningTrack> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("academy_learning_tracks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(AcademyLearningTrack.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Difficulty).HasMaxLength(AcademyDifficulties.MaxLength).IsRequired();
        _ = builder.Property(e => e.SortOrder);
        _ = builder.Property(e => e.TranslationsJson).HasAcademyJsonConversion().IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
    }
}
