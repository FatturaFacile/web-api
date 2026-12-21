// <copyright file="GelatoRecipeLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ArtisanalGelato;

/// <summary>Maps <see cref="GelatoRecipeLine"/> to the gelato_recipe_lines table.</summary>
public sealed class GelatoRecipeLineConfiguration : IEntityTypeConfiguration<GelatoRecipeLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GelatoRecipeLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gelato_recipe_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RecipeId);
        _ = builder.Property(e => e.IngredientId);
        _ = builder.Property(e => e.SubRecipeId);
        _ = builder.Property(e => e.Grams).HasPrecision(12, 3);
        _ = builder.Property(e => e.Position);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<GelatoBalancedRecipe>().WithMany().HasForeignKey(e => e.RecipeId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.RecipeId });
        _ = builder.HasIndex(e => e.IngredientId);
        _ = builder.HasIndex(e => e.SubRecipeId);
    }
}
