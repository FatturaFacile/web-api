// <copyright file="PurchaseSuggestionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PurchaseSuggestion"/> to "procurement_purchase_suggestions".
/// </summary>
public sealed class PurchaseSuggestionConfiguration : IEntityTypeConfiguration<PurchaseSuggestion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseSuggestion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("procurement_purchase_suggestions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.Source).HasMaxLength(PurchaseSuggestion.CodeMaxLength).IsRequired();
        _ = builder.Property(s => s.SourceId).HasMaxLength(PurchaseSuggestion.DescriptionMaxLength);
        _ = builder.Property(s => s.StockItemId);
        _ = builder.Property(s => s.WarehouseId);
        _ = builder.Property(s => s.SupplierId);
        _ = builder.Property(s => s.SupplierCatalogId);
        _ = builder.Property(s => s.Description).HasMaxLength(PurchaseSuggestion.DescriptionMaxLength).IsRequired();
        _ = builder.Property(s => s.Quantity).HasPrecision(18, 4);
        _ = builder.Property(s => s.Uom).HasMaxLength(PurchaseSuggestion.CodeMaxLength).IsRequired();
        _ = builder.Property(s => s.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(s => s.RequiredByDate);
        _ = builder.Property(s => s.Status).HasMaxLength(PurchaseSuggestion.CodeMaxLength).IsRequired();
        _ = builder.Property(s => s.PurchaseOrderId);
        _ = builder.Ignore(s => s.IsOpen);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.TenantId, s.Status });
        _ = builder.HasIndex(s => new { s.TenantId, s.Source, s.SourceId });
    }
}
