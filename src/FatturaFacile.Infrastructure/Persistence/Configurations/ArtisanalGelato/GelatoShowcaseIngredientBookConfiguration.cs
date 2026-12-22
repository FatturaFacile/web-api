// <copyright file="GelatoShowcaseIngredientBookConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ArtisanalGelato;

/// <summary>Maps <see cref="GelatoShowcaseIngredientBook"/> to the gelato_showcase_ingredient_books table.</summary>
public sealed class GelatoShowcaseIngredientBookConfiguration : IEntityTypeConfiguration<GelatoShowcaseIngredientBook>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GelatoShowcaseIngredientBook> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gelato_showcase_ingredient_books");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LocationKey).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Version);
        _ = builder.Property(e => e.PayloadJson).HasColumnName("payload").IsRequired();
        _ = builder.Property(e => e.PublishedAt);
        _ = builder.Property(e => e.PublishedBy);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.LocationKey, e.Version });
    }
}
