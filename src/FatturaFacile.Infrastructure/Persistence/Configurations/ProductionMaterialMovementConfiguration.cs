// <copyright file="ProductionMaterialMovementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ProductionMaterialMovement"/>.</summary>
public sealed class ProductionMaterialMovementConfiguration : IEntityTypeConfiguration<ProductionMaterialMovement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProductionMaterialMovement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_material_movements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.MovementType).HasMaxLength(30).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductionOrderId });
    }
}
