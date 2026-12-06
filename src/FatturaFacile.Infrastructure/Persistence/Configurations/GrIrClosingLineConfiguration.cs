// <copyright file="GrIrClosingLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the lines of the GR/IR closings to "grir_closing_lines".
/// </summary>
public sealed class GrIrClosingLineConfiguration : IEntityTypeConfiguration<GrIrClosingLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GrIrClosingLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("grir_closing_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.RunId).IsRequired();
        _ = builder.Property(l => l.PurchaseOrderId).IsRequired();
        _ = builder.Property(l => l.PurchaseOrderLineId).IsRequired();
        _ = builder.Property(l => l.SupplierId);
        _ = builder.Property(l => l.Currency).HasMaxLength(10);
        _ = builder.Property(l => l.ExchangeRate).HasPrecision(18, 6);
        _ = builder.Property(l => l.OrderedQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.ReceivedQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.ReturnedQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.InvoicedQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.OpenQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.OverInvoicedQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitPrice).HasPrecision(18, 6);
        _ = builder.Property(l => l.Amount).HasPrecision(18, 2);
        _ = builder.Property(l => l.AmountBase).HasPrecision(18, 2);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<GrIrClosingRun>().WithMany().HasForeignKey(l => l.RunId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrder>().WithMany().HasForeignKey(l => l.PurchaseOrderId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<PurchaseOrderLine>().WithMany().HasForeignKey(l => l.PurchaseOrderLineId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => l.RunId);
    }
}
