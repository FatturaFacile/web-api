// <copyright file="OrderAttachmentShareConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="OrderAttachmentShare"/> to "sp_order_attachment_shares".</summary>
public sealed class OrderAttachmentShareConfiguration : IEntityTypeConfiguration<OrderAttachmentShare>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OrderAttachmentShare> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_order_attachment_shares");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PurchaseOrderId);
        _ = builder.Property(e => e.PurchaseOrderLineId);
        _ = builder.Property(e => e.SizeBytes);
        _ = builder.Property(e => e.SharedBy);
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(255);
        _ = builder.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.MimeType).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.StoragePath).HasMaxLength(500).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.PurchaseOrderId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
