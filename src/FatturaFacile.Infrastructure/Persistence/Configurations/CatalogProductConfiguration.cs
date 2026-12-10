// <copyright file="CatalogProductConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CatalogProduct"/> to "products". The option attributes of a variant are a JSON text column; the SKU is
/// unique per tenant among the live rows.
/// </summary>
public sealed class CatalogProductConfiguration : IEntityTypeConfiguration<CatalogProduct>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CatalogProduct> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("products");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.Sku).HasMaxLength(CatalogProduct.SkuMaxLength).IsRequired();
        _ = builder.Property(p => p.Barcode).HasMaxLength(CatalogProduct.BarcodeMaxLength);
        _ = builder.Property(p => p.Name).HasMaxLength(CatalogProduct.NameMaxLength).IsRequired();
        _ = builder.Property(p => p.Description);
        _ = builder.Property(p => p.UnitMeasure).HasMaxLength(CatalogProduct.UnitMeasureMaxLength).IsRequired();
        _ = builder.Property(p => p.CostPrice).HasPrecision(18, 4);
        _ = builder.Property(p => p.SalePrice).HasPrecision(18, 4);
        _ = builder.Property(p => p.TaxRate).HasPrecision(8, 2);
        _ = builder.Property(p => p.TrackInventory);
        _ = builder.Property(p => p.IsActive);
        _ = builder.Property(p => p.CategoryId);
        _ = builder.Property(p => p.BrandId);
        _ = builder.Property(p => p.UnitOfMeasureId);
        _ = builder.Property(p => p.ParentId);
        _ = builder.Property(p => p.IsVariant);
        _ = builder.Ignore(p => p.OptionAttributes);
        _ = builder.Property<Dictionary<string, string>>("_optionAttributes")
            .HasColumnName("attributes")
            .HasConversion(JsonColumnConversions.StringDictionaryConverter, JsonColumnConversions.StringDictionaryComparer);
        _ = builder.Property(p => p.DiscontinueOnZeroStock);
        _ = builder.Property(p => p.MinStock).HasPrecision(18, 4);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CatalogProduct>().WithMany().HasForeignKey(p => p.ParentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ProductCategory>().WithMany().HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<ProductBrand>().WithMany().HasForeignKey(p => p.BrandId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(p => new { p.TenantId, p.Sku }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(p => p.Barcode);
        _ = builder.HasIndex(p => p.ParentId);
        _ = builder.HasIndex(p => p.IsVariant);
    }
}
