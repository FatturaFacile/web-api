// <copyright file="VendorRatingProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="VendorRatingProfile"/> to "sp_vendor_rating_profiles".</summary>
public sealed class VendorRatingProfileConfiguration : IEntityTypeConfiguration<VendorRatingProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<VendorRatingProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_vendor_rating_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WeightDelivery).HasPrecision(5, 2);
        _ = builder.Property(e => e.WeightQuality).HasPrecision(5, 2);
        _ = builder.Property(e => e.WeightPrice).HasPrecision(5, 2);
        _ = builder.Property(e => e.WeightCompliance).HasPrecision(5, 2);
        _ = builder.Property(e => e.ThresholdA).HasPrecision(5, 2);
        _ = builder.Property(e => e.ThresholdB).HasPrecision(5, 2);
        _ = builder.Property(e => e.ThresholdC).HasPrecision(5, 2);
        _ = builder.Property(e => e.WindowMonths);
        _ = builder.HasIndex(e => e.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
