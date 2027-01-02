// <copyright file="SupplierAsnLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>
/// Maps <see cref="SupplierAsnLine"/>.
/// </summary>
public sealed class SupplierAsnLineConfiguration : IEntityTypeConfiguration<SupplierAsnLine>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SupplierAsnLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_asn_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AsnId);
        _ = builder.Property(e => e.LineNumber);
        _ = builder.Property(e => e.PurchaseOrderLineId);
        _ = builder.Property(e => e.StockItemId);
        _ = builder.Property(e => e.ProductionDate);
        _ = builder.Property(e => e.LotExpiryDate);
        _ = builder.Property(e => e.ItemSku).HasMaxLength(80);
        _ = builder.Property(e => e.Description).HasMaxLength(500);
        _ = builder.Property(e => e.Uom).HasMaxLength(20);
        _ = builder.Property(e => e.SupplierLotNumber).HasMaxLength(100);
        _ = builder.Property(e => e.Notes).HasMaxLength(1000);
        _ = builder.Property(e => e.QuantityShipped).HasPrecision(18, 4);
        _ = builder.Property(e => e.QuantityReceived).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.AsnId });
        _ = builder.HasIndex(e => new { e.TenantId, e.PurchaseOrderLineId });
        _ = builder.HasOne<SupplierAsn>().WithMany().HasForeignKey(e => e.AsnId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
