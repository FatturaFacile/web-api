// <copyright file="InvoiceMatchLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the lines of a matching run to "invoice_match_lines".
/// </summary>
public sealed class InvoiceMatchLineConfiguration : IEntityTypeConfiguration<InvoiceMatchLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InvoiceMatchLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("invoice_match_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.RunId).IsRequired();
        _ = builder.Property(l => l.PassiveInvoiceLineId);
        _ = builder.Property(l => l.PurchaseOrderLineId);
        _ = builder.Property(l => l.LineNumber);
        _ = builder.Property(l => l.Description).HasMaxLength(InvoiceMatchLine.DescriptionMaxLength);
        _ = builder.Property(l => l.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(l => l.ReceiptRequired);
        _ = builder.Property(l => l.OrderedQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.ReceivedQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.PreviouslyInvoicedQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.InvoicedQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.OrderedUnitPrice).HasPrecision(18, 6);
        _ = builder.Property(l => l.InvoicedUnitPrice).HasPrecision(18, 6);
        _ = builder.Property(l => l.QuantityVariance).HasPrecision(18, 4);
        _ = builder.Property(l => l.PriceVariance).HasPrecision(18, 6);
        _ = builder.Property(l => l.PriceVariancePercent).HasPrecision(8, 2);
        _ = builder.Property(l => l.AmountVariance).HasPrecision(18, 2);
        _ = builder.Property(l => l.AllowedQuantityVariance).HasPrecision(18, 4);
        _ = builder.Property(l => l.AllowedAmountVariance).HasPrecision(18, 2);
        _ = builder.Property(l => l.GrIrAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.ToleranceRuleId);
        _ = builder.Property(l => l.Reasons);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<InvoiceMatchingRun>().WithMany().HasForeignKey(l => l.RunId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => l.RunId);
        _ = builder.HasIndex(l => l.PurchaseOrderLineId);
    }
}
