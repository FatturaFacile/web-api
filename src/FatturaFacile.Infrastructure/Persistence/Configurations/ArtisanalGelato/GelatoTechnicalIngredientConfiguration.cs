// <copyright file="GelatoTechnicalIngredientConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ArtisanalGelato;

/// <summary>Maps <see cref="GelatoTechnicalIngredient"/> to the gelato_technical_ingredients table.</summary>
public sealed class GelatoTechnicalIngredientConfiguration : IEntityTypeConfiguration<GelatoTechnicalIngredient>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GelatoTechnicalIngredient> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gelato_technical_ingredients");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.NameJson).HasColumnName("name").IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.Pod).HasPrecision(8, 2);
        _ = builder.Property(e => e.Pac).HasPrecision(8, 2);
        _ = builder.Property(e => e.MilkFatPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.OtherFatPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.SlngPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.TotalSolidsPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.WaterPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.SugarPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.SoluteClass).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.FiberPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.ProteinPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.KcalPer100g).HasColumnName("kcal_per_100g").HasPrecision(7, 1);
        _ = builder.Property(e => e.CostPerKg).HasPrecision(10, 4);
        _ = builder.Property(e => e.Brix).HasPrecision(5, 1);
        _ = builder.Property(e => e.CocoaButterPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.CocoaMassPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.AllergensJson).HasColumnName("allergens").IsRequired();
        _ = builder.Property(e => e.IsVegan);
        _ = builder.Property(e => e.IsDefrosted);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.StockItemId);
        _ = builder.Property(e => e.StockUnitGrams).HasPrecision(12, 3);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasIndex(e => new { e.TenantId, e.Category });
        _ = builder.HasIndex(e => new { e.TenantId, e.StockItemId });
    }
}
