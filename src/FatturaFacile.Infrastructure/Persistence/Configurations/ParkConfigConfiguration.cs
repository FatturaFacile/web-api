// <copyright file="ParkConfigConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ParkConfig"/> to the Laravel table "adv_park_configs".
/// </summary>
public sealed class ParkConfigConfiguration : IEntityTypeConfiguration<ParkConfig>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ParkConfig> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adv_park_configs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BufferMinutes);
        _ = builder.Property(e => e.TeacherFreeRatio);
        _ = builder.Property(e => e.TeacherFreePerDisabled);
        _ = builder.Property(e => e.PicnicCapacity);
        _ = builder.Property(e => e.WaiverVersionId).HasMaxLength(SafetyWaiver.VersionMaxLength).IsRequired();
        _ = builder.Property(e => e.WristbandPalette).HasJsonListConversion();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
