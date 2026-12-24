// <copyright file="CustomsDeclarationItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsDeclarationItem"/> to the customs_declaration_items table.</summary>
public sealed class CustomsDeclarationItemConfiguration : IEntityTypeConfiguration<CustomsDeclarationItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsDeclarationItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_declaration_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DeclarationId);
        _ = builder.Property(e => e.LineNumber);
        _ = builder.Property(e => e.TraderItemId).HasMaxLength(16);
        _ = builder.Property(e => e.Description).HasMaxLength(280).IsRequired();
        _ = builder.Property(e => e.CommodityCode).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.StatisticalCode);
        _ = builder.Property(e => e.GrossMass).HasPrecision(12, 3);
        _ = builder.Property(e => e.NetMass).HasPrecision(12, 3);
        _ = builder.Property(e => e.AdditionalUnit).HasPrecision(10, 1);
        _ = builder.Property(e => e.PermitObligation);
        _ = builder.Property(e => e.NonCustomsLawObligation);
        _ = builder.Property(e => e.IsRepair);
        _ = builder.Property(e => e.CustomsClearanceType);
        _ = builder.Property(e => e.CommercialGood);
        _ = builder.Property(e => e.StatisticalValue).HasPrecision(12, 2);
        _ = builder.Property(e => e.VatValue).HasPrecision(12, 2);
        _ = builder.Property(e => e.VatCode);
        _ = builder.Property(e => e.DutyRate).HasPrecision(9, 2);
        _ = builder.Property(e => e.OriginCountry).HasMaxLength(2);
        _ = builder.Property(e => e.Preference);
        _ = builder.Property(e => e.PackagingType).HasMaxLength(3);
        _ = builder.Property(e => e.PackageQuantity);
        _ = builder.Property(e => e.PackagingReference).HasMaxLength(42);
        _ = builder.Property(e => e.ProducedDocuments);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CustomsDeclaration>().WithMany().HasForeignKey(e => e.DeclarationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CatalogProduct>().WithMany().HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.DeclarationId, e.LineNumber });
        _ = builder.HasIndex(e => new { e.TenantId, e.CommodityCode });
    }
}
