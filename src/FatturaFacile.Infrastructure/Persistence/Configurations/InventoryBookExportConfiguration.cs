// <copyright file="InventoryBookExportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryBookExport"/> to "inventory_book_exports".
/// </summary>
public sealed class InventoryBookExportConfiguration : IEntityTypeConfiguration<InventoryBookExport>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InventoryBookExport> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_book_exports");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.AsOf);
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.RowsCount);
        _ = builder.Property(e => e.TotalQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalValue).HasPrecision(18, 2);
        _ = builder.Property(e => e.GlInventoryBalance).HasPrecision(18, 2);
        _ = builder.Property(e => e.Difference).HasPrecision(18, 2);
        _ = builder.Property(e => e.MethodBreakdown).IsRequired();
        _ = builder.Property(e => e.Payload).IsRequired();
        _ = builder.Property(e => e.Checksum).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.GeneratedBy);
        _ = builder.Property(e => e.GeneratedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Year });
    }
}
