// <copyright file="ExternalCatalogItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierCatalogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierCatalogs;

/// <summary>
/// Mapping of <see cref="ExternalCatalogItem"/>.
/// </summary>
public sealed class ExternalCatalogItemConfiguration : IEntityTypeConfiguration<ExternalCatalogItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExternalCatalogItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sc_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierSku).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.ManufacturerCode).HasMaxLength(80);
        _ = builder.Property(e => e.ManufacturerKey).HasMaxLength(80);
        _ = builder.Property(e => e.ManufacturerName).HasMaxLength(120);
        _ = builder.Property(e => e.EanGtin).HasMaxLength(14);
        _ = builder.Property(e => e.EtimClassCode).HasMaxLength(20);
        _ = builder.Property(e => e.EtimVersion).HasMaxLength(20);
        _ = builder.Property(e => e.MerchandiseGroupCode).HasMaxLength(40);
        _ = builder.Property(e => e.ShortDescription).HasMaxLength(500);
        _ = builder.Property(e => e.LongDescription).HasMaxLength(4000);
        _ = builder.Property(e => e.UnitOfMeasure).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.DiscountFamilyCode).HasMaxLength(40);
        _ = builder.Property(e => e.AvailabilityStatus).HasMaxLength(20);
        _ = builder.Property(e => e.ListPrice).HasPrecision(18, 4);
        _ = builder.Property(e => e.NetPrice).HasPrecision(18, 4);
        _ = builder.Property(e => e.VatRate).HasPrecision(6, 3);
        _ = builder.Property(e => e.Discount1).HasPrecision(6, 3);
        _ = builder.Property(e => e.Discount2).HasPrecision(6, 3);
        _ = builder.Property(e => e.Discount3).HasPrecision(6, 3);
        _ = builder.Property(e => e.Moq).HasPrecision(18, 4);
        _ = builder.Property(e => e.OrderMultiple).HasPrecision(18, 4);
        _ = builder.Property(e => e.StockQuantitySupplier).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId, e.SupplierSku });
        _ = builder.HasIndex(e => new { e.TenantId, e.EanGtin });
        _ = builder.HasIndex(e => new { e.TenantId, e.ManufacturerKey });
        _ = builder.HasIndex(e => new { e.TenantId, e.EtimClassCode });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
