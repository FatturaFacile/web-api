// <copyright file="GelatoBalancedRecipeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ArtisanalGelato;

/// <summary>Maps <see cref="GelatoBalancedRecipe"/> to the gelato_balanced_recipes table.</summary>
public sealed class GelatoBalancedRecipeConfiguration : IEntityTypeConfiguration<GelatoBalancedRecipe>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GelatoBalancedRecipe> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gelato_balanced_recipes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.NameJson).HasColumnName("name").IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.Kind).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.BatchWeightGrams).HasPrecision(12, 2);
        _ = builder.Property(e => e.ServingPortionGrams).HasPrecision(8, 2);
        _ = builder.Property(e => e.TubWeightGrams).HasPrecision(8, 2);
        _ = builder.Property(e => e.IsDefrosted);
        _ = builder.Property(e => e.CalculatedPodPercent).HasPrecision(8, 2);
        _ = builder.Property(e => e.CalculatedPacIndex).HasPrecision(8, 2);
        _ = builder.Property(e => e.MilkFatPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.OtherFatPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.SlngPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.SlngMaxSafeThreshold).HasPrecision(6, 2);
        _ = builder.Property(e => e.TotalSolidsPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.IdealServingTempCelsius).HasPrecision(5, 1);
        _ = builder.Property(e => e.OverrunPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.FoodCostPerKg).HasPrecision(10, 4);
        _ = builder.Property(e => e.MetricsJson).HasColumnName("metrics");
        _ = builder.Property(e => e.AllergensJson).HasColumnName("allergens");
        _ = builder.Property(e => e.DietaryJson).HasColumnName("dietary");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasIndex(e => new { e.TenantId, e.Kind });
    }
}
