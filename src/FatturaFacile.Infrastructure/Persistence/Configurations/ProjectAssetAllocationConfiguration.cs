// <copyright file="ProjectAssetAllocationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ProjectAssetAllocation"/> to the Laravel table "eam_project_asset_allocations".</summary>
public sealed class ProjectAssetAllocationConfiguration : IEntityTypeConfiguration<ProjectAssetAllocation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProjectAssetAllocation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_project_asset_allocations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId).IsRequired();
        _ = builder.Property(e => e.ProjectId).IsRequired();
        _ = builder.Property(e => e.AllocatedFrom);
        _ = builder.Property(e => e.AllocatedTo);
        _ = builder.Property(e => e.HourlyRate).HasPrecision(15, 2);
        _ = builder.Property(e => e.DailyRate).HasPrecision(15, 2);
        _ = builder.Property(e => e.UtilizedHours).HasPrecision(15, 2);
        _ = builder.Property(e => e.UtilizedDays).HasPrecision(15, 2);
        _ = builder.Property(e => e.AttributedCost).HasPrecision(15, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.AllocatedByUserId);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.Property(e => e.ReleasedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId });
    }
}
