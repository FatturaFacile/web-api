// <copyright file="ProductDangerousProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ProductDangerousProfile"/>.</summary>
public sealed class ProductDangerousProfileConfiguration : IEntityTypeConfiguration<ProductDangerousProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProductDangerousProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("product_dangerous_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SignalWord).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.CustomTechnicalNameIt).HasMaxLength(300);
        _ = builder.Property(e => e.CustomTechnicalNameDe).HasMaxLength(300);
        _ = builder.Property(e => e.CustomTechnicalNameFr).HasMaxLength(300);
        _ = builder.Property(e => e.CustomTechnicalNameEn).HasMaxLength(300);
        _ = builder.Property(e => e.ContentUnit).HasMaxLength(2);
        _ = builder.Property(e => e.UfiCode).HasMaxLength(19);
        _ = builder.Property(e => e.SwissRpcSzid).HasMaxLength(40);
        _ = builder.Property(e => e.StorageClassTrgs510).HasMaxLength(20);
        _ = builder.Property(e => e.SuvaVkfNotes).HasMaxLength(5000);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.IsDangerousGood);
        _ = builder.Property(e => e.AdrUnCatalogId);
        _ = builder.Property(e => e.IsLimitedQuantity);
        _ = builder.Property(e => e.IsExceptedQuantity);
        _ = builder.Property(e => e.GhsPictograms);
        _ = builder.Property(e => e.HazardStatements);
        _ = builder.Property(e => e.PrecautionaryStatements);
        _ = builder.Property(e => e.CasNumbers);
        _ = builder.Property(e => e.EcNumbers);
        _ = builder.Property(e => e.NetExplosiveMassKg).HasPrecision(12, 4);
        _ = builder.Property(e => e.DensityKgL).HasPrecision(8, 4);
        _ = builder.Property(e => e.ContentPerUnit).HasPrecision(12, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductId });
        _ = builder.HasIndex(e => new { e.AdrUnCatalogId });
    }
}
