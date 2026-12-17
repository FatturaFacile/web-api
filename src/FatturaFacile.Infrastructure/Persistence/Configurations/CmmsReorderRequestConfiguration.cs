// <copyright file="CmmsReorderRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CmmsReorderRequest"/>.</summary>
public sealed class CmmsReorderRequestConfiguration : IEntityTypeConfiguration<CmmsReorderRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CmmsReorderRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cmms_reorder_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Number).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SparePartId).IsRequired();
        _ = builder.Property(e => e.ProductId).IsRequired();
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.Quantity).HasPrecision(14, 4);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.Trigger).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.WorkOrderId);
        _ = builder.Property(e => e.PurchaseRequisitionId);
        _ = builder.Property(e => e.RequestedBy);
        _ = builder.Property(e => e.DecidedBy);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.Notes).HasMaxLength(4000);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductId, e.Status });
    }
}
