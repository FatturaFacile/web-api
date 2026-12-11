// <copyright file="PortalMovementRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PortalMovementRequest"/> to "portal_movement_requests".
/// </summary>
public sealed class PortalMovementRequestConfiguration : IEntityTypeConfiguration<PortalMovementRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PortalMovementRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("portal_movement_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.ContactId).IsRequired();
        _ = builder.Property(r => r.WarehouseId).IsRequired();
        _ = builder.Property(r => r.StockItemId).IsRequired();
        _ = builder.Property(r => r.LotId);
        _ = builder.Property(r => r.RequestType).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.Quantity).HasPrecision(14, 4);
        _ = builder.Property(r => r.RequestedDate);
        _ = builder.Property(r => r.Notes);
        _ = builder.Property(r => r.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.DecidedBy);
        _ = builder.Property(r => r.DecidedAt);
        _ = builder.Property(r => r.DecisionNote);
        _ = builder.Property(r => r.StockReservationId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(r => r.ContactId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(r => r.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(r => r.StockItemId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(r => r.LotId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<StockReservation>().WithMany().HasForeignKey(r => r.StockReservationId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(r => new { r.TenantId, r.Status });
    }
}
