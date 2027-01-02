// <copyright file="SupplierAsnConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>
/// Maps <see cref="SupplierAsn"/>.
/// </summary>
public sealed class SupplierAsnConfiguration : IEntityTypeConfiguration<SupplierAsn>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SupplierAsn> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_asns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.PurchaseOrderId);
        _ = builder.Property(e => e.SupplierDdtDate);
        _ = builder.Property(e => e.ShipDate);
        _ = builder.Property(e => e.ExpectedArrivalDate);
        _ = builder.Property(e => e.PackagesCount);
        _ = builder.Property(e => e.CreatedByUserId);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.ReceivingStartedAt);
        _ = builder.Property(e => e.ReceivedAt);
        _ = builder.Property(e => e.CancelledAt);
        _ = builder.Property(e => e.LastPurchaseReceiptId);
        _ = builder.Property(e => e.AsnNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SupplierDdtNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.CarrierName).HasMaxLength(150);
        _ = builder.Property(e => e.TrackingNumber).HasMaxLength(100);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.Property(e => e.CancelReason).HasMaxLength(1000);
        _ = builder.Property(e => e.GrossWeightKg).HasPrecision(18, 3);
        _ = builder.HasIndex(e => new { e.TenantId, e.AsnNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.PurchaseOrderId });
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierDdtNumber });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
