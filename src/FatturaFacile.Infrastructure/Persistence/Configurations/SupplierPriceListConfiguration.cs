// <copyright file="SupplierPriceListConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of the prices of the supplier catalogue entries.
/// </summary>
public sealed class SupplierPriceListConfiguration : IEntityTypeConfiguration<SupplierPriceList>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierPriceList> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("supplier_price_lists");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.SupplierCatalogId).IsRequired();
        _ = builder.Property(p => p.Currency).HasMaxLength(SupplierPriceList.CurrencyLength).IsRequired();
        _ = builder.Property(p => p.MinQuantity).HasPrecision(18, 4);
        _ = builder.Property(p => p.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(p => p.ValidFrom);
        _ = builder.Property(p => p.ValidTo);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SupplierCatalog>().WithMany().HasForeignKey(p => p.SupplierCatalogId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => new { p.SupplierCatalogId, p.Currency });
    }
}
