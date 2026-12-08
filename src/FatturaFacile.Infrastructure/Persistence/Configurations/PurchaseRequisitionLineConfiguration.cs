// <copyright file="PurchaseRequisitionLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PurchaseRequisitionLine"/> to "purchase_requisition_lines".
/// </summary>
public sealed class PurchaseRequisitionLineConfiguration : IEntityTypeConfiguration<PurchaseRequisitionLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseRequisitionLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_requisition_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.LineNumber);
        _ = builder.Property(l => l.ItemType).HasMaxLength(20).IsRequired();
        _ = builder.Property(l => l.Description).HasMaxLength(1000).IsRequired();
        _ = builder.Property(l => l.Quantity).HasPrecision(12, 4);
        _ = builder.Property(l => l.UnitOfMeasure).HasMaxLength(32).IsRequired();
        _ = builder.Property(l => l.EstimatedUnitPrice).HasPrecision(15, 4);
        _ = builder.Property(l => l.EstimatedLineTotal).HasPrecision(15, 2);
        _ = builder.Property(l => l.ConvertedQuantity).HasPrecision(12, 4);
        _ = builder.Property(l => l.ConversionStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(l => l.QuantityQuoted).HasPrecision(12, 4);
        _ = builder.Property(l => l.QuantityOrdered).HasPrecision(12, 4);
        _ = builder.Property(l => l.SourcingStatus).HasMaxLength(30).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseRequisition>().WithMany().HasForeignKey(l => l.PurchaseRequisitionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => l.PurchaseRequisitionId);
    }
}
