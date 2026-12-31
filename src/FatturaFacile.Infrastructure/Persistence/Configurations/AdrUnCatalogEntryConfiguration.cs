// <copyright file="AdrUnCatalogEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AdrUnCatalogEntry"/>.</summary>
public sealed class AdrUnCatalogEntryConfiguration : IEntityTypeConfiguration<AdrUnCatalogEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AdrUnCatalogEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adr_un_catalog");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CatalogKey).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.UnNumber).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.ProperShippingNameIt).HasMaxLength(300).IsRequired();
        _ = builder.Property(e => e.ProperShippingNameDe).HasMaxLength(300).IsRequired();
        _ = builder.Property(e => e.ProperShippingNameFr).HasMaxLength(300).IsRequired();
        _ = builder.Property(e => e.ProperShippingNameEn).HasMaxLength(300).IsRequired();
        _ = builder.Property(e => e.HazardClass).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.QuantityBasis).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.ClassificationCode).HasMaxLength(10);
        _ = builder.Property(e => e.PackingGroup).HasMaxLength(3);
        _ = builder.Property(e => e.TunnelRestrictionCode).HasMaxLength(12);
        _ = builder.Property(e => e.LqUnit).HasMaxLength(2);
        _ = builder.Property(e => e.EqCode).HasMaxLength(3);
        _ = builder.Property(e => e.Labels);
        _ = builder.Property(e => e.SpecialProvisions);
        _ = builder.Property(e => e.TransportCategory);
        _ = builder.Property(e => e.EnvironmentalHazard);
        _ = builder.Property(e => e.RequiresTechnicalName);
        _ = builder.Property(e => e.LqMaxQuantity).HasPrecision(12, 3);
        _ = builder.HasIndex(e => new { e.TenantId, e.CatalogKey });
        _ = builder.HasIndex(e => new { e.UnNumber, e.PackingGroup });
    }
}
