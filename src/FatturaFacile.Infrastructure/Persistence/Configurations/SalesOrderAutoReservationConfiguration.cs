// <copyright file="SalesOrderAutoReservationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SalesOrderAutoReservation"/> to "sales_order_auto_reservations".
/// </summary>
public sealed class SalesOrderAutoReservationConfiguration : IEntityTypeConfiguration<SalesOrderAutoReservation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SalesOrderAutoReservation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sales_order_auto_reservations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.CompanyId);
        _ = builder.Property(r => r.SalesOrderId).IsRequired();
        _ = builder.Property(r => r.WarehouseId).IsRequired();
        _ = builder.Property(r => r.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.ReservedLines);
        _ = builder.Property(r => r.ShortLines);
        _ = builder.Property(r => r.ShortQuantity).HasPrecision(18, 4);
        _ = builder.Property(r => r.LinesJson).IsRequired();
        _ = builder.Property(r => r.FailureReason).HasMaxLength(1000);
        _ = builder.Property(r => r.Attempts);
        _ = builder.Property(r => r.ProcessedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SalesOrder>().WithMany().HasForeignKey(r => r.SalesOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(r => r.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(r => new { r.SalesOrderId, r.WarehouseId });
    }
}
