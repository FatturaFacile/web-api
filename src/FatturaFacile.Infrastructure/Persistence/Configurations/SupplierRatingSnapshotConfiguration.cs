// <copyright file="SupplierRatingSnapshotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierMaster;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SupplierRatingSnapshot"/> to "supplier_rating_snapshots".</summary>
public sealed class SupplierRatingSnapshotConfiguration : IEntityTypeConfiguration<SupplierRatingSnapshot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierRatingSnapshot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_rating_snapshots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Trigger).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Tier).HasMaxLength(1).IsRequired();
        _ = builder.Property(e => e.Score).HasPrecision(5, 2);
        _ = builder.Property(e => e.OtifScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.QualityScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.PriceScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.ComplianceScore).HasPrecision(5, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Supplier>().WithMany().HasForeignKey(e => e.SupplierId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId, e.CalculatedAt });
    }
}
