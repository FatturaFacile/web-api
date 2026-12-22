// <copyright file="GelatoScaleReadingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ArtisanalGelato;

/// <summary>Maps <see cref="GelatoScaleReading"/> to the gelato_scale_readings table.</summary>
public sealed class GelatoScaleReadingConfiguration : IEntityTypeConfiguration<GelatoScaleReading>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GelatoScaleReading> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gelato_scale_readings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LotId);
        _ = builder.Property(e => e.IngredientId);
        _ = builder.Property(e => e.Grams).HasPrecision(12, 3);
        _ = builder.Property(e => e.Source).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.Device).HasMaxLength(64);
        _ = builder.Property(e => e.ReadAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.LotId });
    }
}
