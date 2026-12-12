// <copyright file="StockLotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockLot"/> to "stock_lots".
/// </summary>
public sealed class StockLotConfiguration : IEntityTypeConfiguration<StockLot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockLot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_lots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.CompanyId);
        _ = builder.Property(l => l.StockItemId).IsRequired();
        _ = builder.Property(l => l.ProductId);
        _ = builder.Property(l => l.SupplierId);
        _ = builder.Property(l => l.LotNumber).HasMaxLength(StockLot.LotNumberMaxLength).IsRequired();
        _ = builder.Property(l => l.LotLevel).HasMaxLength(20).IsRequired();
        _ = builder.Property(l => l.SupplierLotNumber).HasMaxLength(StockLot.LotNumberMaxLength);
        _ = builder.Property(l => l.ManufacturingDate);
        _ = builder.Property(l => l.ProductionDate);
        _ = builder.Property(l => l.ExpirationDate);
        _ = builder.Property(l => l.BestBeforeDate);
        _ = builder.Property(l => l.RemovalAlertDate);
        _ = builder.Property(l => l.SerialOrSscc).HasMaxLength(StockLot.LotNumberMaxLength);
        _ = builder.Property(l => l.ReceivedAt);
        _ = builder.Property(l => l.QuarantinedAt);
        _ = builder.Property(l => l.QuarantineReason).HasMaxLength(1000);
        _ = builder.Property(l => l.QuarantineLocationId);
        _ = builder.Property(l => l.IsQuarantined);
        _ = builder.Property(l => l.ComplianceStatus).HasMaxLength(50);
        _ = builder.Property(l => l.BlockReason).HasMaxLength(1000);
        _ = builder.Property(l => l.BlockedAt);
        _ = builder.Property(l => l.BlockedBy);
        _ = builder.Property(l => l.CertificationScheme).HasMaxLength(100);
        _ = builder.Property(l => l.CertificationReference).HasMaxLength(150);
        _ = builder.Property(l => l.CertificationDate);
        _ = builder.Property(l => l.CoaReference).HasMaxLength(150);
        _ = builder.Property(l => l.CoaDocumentPath).HasMaxLength(500);
        _ = builder.Property(l => l.CoaOriginalName).HasMaxLength(255);
        _ = builder.Property(l => l.CoaMimeType).HasMaxLength(150);
        _ = builder.Property(l => l.CoaSize);
        _ = builder.Property(l => l.Notes).HasMaxLength(4000);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(l => l.StockItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CatalogProduct>().WithMany().HasForeignKey(l => l.ProductId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(l => l.SupplierId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(l => new { l.TenantId, l.StockItemId, l.LotNumber });
        _ = builder.HasIndex(l => l.ExpirationDate);
        _ = builder.HasIndex(l => l.SupplierId);
    }
}
