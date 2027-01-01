// <copyright file="VendorRatingSnapshotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="VendorRatingSnapshot"/> to "sp_vendor_rating_snapshots".</summary>
public sealed class VendorRatingSnapshotConfiguration : IEntityTypeConfiguration<VendorRatingSnapshot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<VendorRatingSnapshot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_vendor_rating_snapshots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.PeriodFrom);
        _ = builder.Property(e => e.PeriodTo);
        _ = builder.Property(e => e.Trigger).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.IdempotencyKey).HasMaxLength(40);
        _ = builder.Property(e => e.Kpis).IsRequired();
        _ = builder.Property(e => e.Profile).IsRequired();
        _ = builder.Property(e => e.BlockingReasons).IsRequired();
        _ = builder.Property(e => e.TotalScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.PreviousScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.ScoreDelta).HasPrecision(5, 2);
        _ = builder.Property(e => e.Tier).HasMaxLength(10);
        _ = builder.Property(e => e.PreviousTier).HasMaxLength(10);
        _ = builder.Property(e => e.IsLatest);
        _ = builder.Property(e => e.ComputedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId, e.IdempotencyKey }).IsUnique().HasFilter("deleted_at IS NULL AND idempotency_key IS NOT NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.IsLatest, e.SupplierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
