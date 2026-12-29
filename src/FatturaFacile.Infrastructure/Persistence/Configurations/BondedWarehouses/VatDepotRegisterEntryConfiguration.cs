// <copyright file="VatDepotRegisterEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.BondedWarehouses;

/// <summary>
/// Mapping of <see cref="VatDepotRegisterEntry"/>.
/// </summary>
public sealed class VatDepotRegisterEntryConfiguration : IEntityTypeConfiguration<VatDepotRegisterEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<VatDepotRegisterEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("vat_depot_50bis_registers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.MovementType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.LotReference).HasMaxLength(100);
        _ = builder.Property(e => e.Quantity).HasPrecision(16, 4);
        _ = builder.Property(e => e.BaseGoodsValue).HasPrecision(16, 2);
        _ = builder.Property(e => e.StorageAndProcessingServicesValue).HasPrecision(16, 2);
        _ = builder.Property(e => e.TotalTaxableExtractionBase).HasPrecision(16, 2);
        _ = builder.Property(e => e.VatRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.VatAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.SdiDocumentType).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.F24PaymentReference).HasMaxLength(60);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CustomsWarehouseAuthorization>().WithMany().HasForeignKey(e => e.AuthorizationId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<CatalogProduct>().WithMany().HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(e => e.SelfInvoiceId).OnDelete(DeleteBehavior.SetNull);

        _ = builder.HasIndex(e => new { e.TenantId, e.AuthorizationId, e.RegisterProgressiveNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductId, e.LotReference });
    }
}
