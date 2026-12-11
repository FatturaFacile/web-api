// <copyright file="StockPickListConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockPickList"/> to "stock_pick_lists".
/// </summary>
public sealed class StockPickListConfiguration : IEntityTypeConfiguration<StockPickList>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockPickList> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_pick_lists");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.CompanyId);
        _ = builder.Property(l => l.WarehouseId).IsRequired();
        _ = builder.Property(l => l.PickListNumber).HasMaxLength(100).IsRequired();
        _ = builder.Property(l => l.AssignedPickerUserId);
        _ = builder.Property(l => l.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(l => l.OriginDocumentType).HasMaxLength(StockPickList.OriginTypeMaxLength);
        _ = builder.Property(l => l.OriginDocumentId);
        _ = builder.Property(l => l.Shortages);
        _ = builder.Property(l => l.CompletedAt);
        _ = builder.Property(l => l.PickWaveId);
        _ = builder.Property(l => l.DeliveryNoteId);
        _ = builder.Property(l => l.ShippedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(l => l.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => new { l.TenantId, l.PickListNumber });
        _ = builder.HasIndex(l => new { l.WarehouseId, l.Status });
    }
}
