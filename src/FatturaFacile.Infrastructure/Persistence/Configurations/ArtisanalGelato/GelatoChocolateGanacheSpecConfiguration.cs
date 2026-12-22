// <copyright file="GelatoChocolateGanacheSpecConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ArtisanalGelato;

/// <summary>Maps <see cref="GelatoChocolateGanacheSpec"/> to the gelato_chocolate_ganache_specs table.</summary>
public sealed class GelatoChocolateGanacheSpecConfiguration : IEntityTypeConfiguration<GelatoChocolateGanacheSpec>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GelatoChocolateGanacheSpec> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gelato_chocolate_ganache_specs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RecipeId);
        _ = builder.Property(e => e.ChocolateType).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.CocoaButterPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.CocoaMassPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.WaterPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.WaterActivity).HasPrecision(5, 3);
        _ = builder.Property(e => e.ShelfLifeDays);
        _ = builder.Property(e => e.RiskBand).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.TemperingCurveJson).HasColumnName("tempering_curve");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.RecipeId });
    }
}
