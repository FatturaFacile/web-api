// <copyright file="CatalogPriceDiffItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierCatalogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierCatalogs;

/// <summary>
/// Mapping of <see cref="CatalogPriceDiffItem"/>.
/// </summary>
public sealed class CatalogPriceDiffItemConfiguration : IEntityTypeConfiguration<CatalogPriceDiffItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CatalogPriceDiffItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sc_price_diff_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierSku).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.ManufacturerCode).HasMaxLength(80);
        _ = builder.Property(e => e.EanGtin).HasMaxLength(14);
        _ = builder.Property(e => e.Description).HasMaxLength(500);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.OldListPrice).HasPrecision(18, 4);
        _ = builder.Property(e => e.NewListPrice).HasPrecision(18, 4);
        _ = builder.Property(e => e.OldNetPrice).HasPrecision(18, 4);
        _ = builder.Property(e => e.NewNetPrice).HasPrecision(18, 4);
        _ = builder.Property(e => e.DeltaPercent).HasPrecision(18, 3);
        _ = builder.Property(e => e.ProductCostPrice).HasPrecision(18, 4);
        _ = builder.Property(e => e.ProductSalePrice).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.ReportId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
