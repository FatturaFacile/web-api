// <copyright file="PurchaseOrderLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PurchaseOrderLine"/> to "purchase_order_lines" (the lines of the procurement module; the purchasing API
/// keeps its own lines in "purchase_order_items").
/// </summary>
public sealed class PurchaseOrderLineConfiguration : IEntityTypeConfiguration<PurchaseOrderLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseOrderLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_order_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.PurchaseOrderId).IsRequired();
        _ = builder.Property(l => l.LineNumber);
        _ = builder.Property(l => l.SupplierCatalogId);
        _ = builder.Property(l => l.SupplierContractLineId);
        _ = builder.Property(l => l.SalesOrderLineId);
        _ = builder.Property(l => l.SourceLineId);
        _ = builder.Property(l => l.RfqLineId);
        _ = builder.Property(l => l.SupplierBidLineId);
        _ = builder.Property(l => l.CostCenterId);
        _ = builder.Property(l => l.ProjectId);
        _ = builder.Property(l => l.Description).HasMaxLength(PurchaseOrderLine.DescriptionMaxLength).IsRequired();
        _ = builder.Property(l => l.QuantityOrdered).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityReceived).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityInvoiced).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityCancelled).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityReturned).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityBaseReceived).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityConfirmed).HasPrecision(18, 4);
        _ = builder.Property(l => l.Uom).HasMaxLength(PurchaseOrderLine.UomMaxLength).IsRequired();
        _ = builder.Property(l => l.BaseUom).HasMaxLength(PurchaseOrderLine.UomMaxLength);
        _ = builder.Property(l => l.UomConversionFactor).HasPrecision(18, 6);
        _ = builder.Property(l => l.QuantityBaseOrdered).HasPrecision(18, 4);
        _ = builder.Property(l => l.DiscountCascade);
        _ = builder.Property(l => l.DiscountPercentEffective).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(l => l.ListUnitPrice).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitWeight).HasPrecision(18, 4);
        _ = builder.Property(l => l.TaxRate).HasPrecision(5, 2);
        _ = builder.Property(l => l.LineNetAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.LineTaxAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.LineTotalAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.IsClosed);
        _ = builder.Property(l => l.ReceiptRequired);
        _ = builder.Property(l => l.ExpectedDeliveryDate);
        _ = builder.Property(l => l.ConfirmedDeliveryDate);
        _ = builder.Property(l => l.PromisedDeliveryDate);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrder>().WithMany().HasForeignKey(l => l.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SupplierCatalog>().WithMany().HasForeignKey(l => l.SupplierCatalogId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<SupplierContractLine>().WithMany().HasForeignKey(l => l.SupplierContractLineId).OnDelete(DeleteBehavior.SetNull);

        _ = builder.HasIndex(l => new { l.PurchaseOrderId, l.LineNumber });
        _ = builder.HasIndex(l => l.SupplierContractLineId);
    }
}
