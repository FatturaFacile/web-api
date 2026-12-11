// <copyright file="StockSerialNumberConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockSerialNumber"/> to "stock_serial_numbers".
/// </summary>
public sealed class StockSerialNumberConfiguration : IEntityTypeConfiguration<StockSerialNumber>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockSerialNumber> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_serial_numbers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.StockItemId).IsRequired();
        _ = builder.Property(s => s.SerialNumber).HasMaxLength(StockSerialNumber.SerialNumberMaxLength).IsRequired();
        _ = builder.Property(s => s.Status).HasMaxLength(50).IsRequired();
        _ = builder.Property(s => s.CurrentWarehouseBinId);
        _ = builder.Property(s => s.LotId);
        _ = builder.Property(s => s.ComplianceStatus).HasMaxLength(50);
        _ = builder.Property(s => s.BlockReason).HasMaxLength(1000);
        _ = builder.Property(s => s.BlockedAt);
        _ = builder.Property(s => s.BlockedBy);
        _ = builder.Property(s => s.WarrantyStartDate);
        _ = builder.Property(s => s.WarrantyEndDate);
        _ = builder.Property(s => s.ContactId);
        _ = builder.Property(s => s.PurchaseDate);
        _ = builder.Property(s => s.PurchaseValue).HasPrecision(18, 2);
        _ = builder.Property(s => s.PurchaseCurrency).HasMaxLength(3);
        _ = builder.Property(s => s.WarrantyTerms).HasMaxLength(2000);
        _ = builder.Property(s => s.CurrentWarehouseId);
        _ = builder.Property(s => s.WarrantyMonths);
        _ = builder.Property(s => s.SalesDeliveryNoteId);
        _ = builder.Property(s => s.InvoiceId);
        _ = builder.Property(s => s.Notes).HasMaxLength(2000);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(s => s.StockItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(s => s.CurrentWarehouseBinId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(s => s.LotId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(s => s.CurrentWarehouseId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(s => s.ContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(s => new { s.TenantId, s.StockItemId, s.SerialNumber });
        _ = builder.HasIndex(s => new { s.TenantId, s.SerialNumber, s.Status });
    }
}
