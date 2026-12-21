// <copyright file="GelatoLotMaterialConsumptionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ArtisanalGelato;

/// <summary>Maps <see cref="GelatoLotMaterialConsumption"/> to the gelato_lot_material_consumptions table.</summary>
public sealed class GelatoLotMaterialConsumptionConfiguration : IEntityTypeConfiguration<GelatoLotMaterialConsumption>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GelatoLotMaterialConsumption> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gelato_lot_material_consumptions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LotId);
        _ = builder.Property(e => e.IngredientId);
        _ = builder.Property(e => e.SourceLotId);
        _ = builder.Property(e => e.RawLotCode).HasMaxLength(64);
        _ = builder.Property(e => e.Grams).HasPrecision(12, 3);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<GelatoPasteurizationChurnLot>().WithMany().HasForeignKey(e => e.LotId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.LotId });
        _ = builder.HasIndex(e => e.SourceLotId);
    }
}
