// <copyright file="AssetLocationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AssetLocation"/> to the Laravel table "eam_asset_locations".</summary>
public sealed class AssetLocationConfiguration : IEntityTypeConfiguration<AssetLocation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssetLocation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_asset_locations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ParentId);
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.Code).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.LocationType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Address).HasMaxLength(255);
        _ = builder.Property(e => e.City).HasMaxLength(100);
        _ = builder.Property(e => e.Country).HasMaxLength(5).IsRequired();
        _ = builder.Property(e => e.Latitude).HasPrecision(10, 7);
        _ = builder.Property(e => e.Longitude).HasPrecision(10, 7);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        _ = builder.HasIndex(e => e.ParentId);
    }
}
