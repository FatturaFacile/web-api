// <copyright file="ManufacturingMesConsumptionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMesConsumption"/>.</summary>
public sealed class ManufacturingMesConsumptionConfiguration : IEntityTypeConfiguration<ManufacturingMesConsumption>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMesConsumption> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_mes_material_consumptions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PhaseId);
        _ = builder.Property(e => e.ProductionOrderLineId);
        _ = builder.Property(e => e.ItemId);
        _ = builder.Property(e => e.LotId);
        _ = builder.Property(e => e.LotCode).HasMaxLength(64);
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.MaterialMovementId);
        _ = builder.Property(e => e.OperatorId);
        _ = builder.Property(e => e.ConsumedAt);
        _ = builder.Property(e => e.SettledQuantity).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.PhaseId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductionOrderLineId });
    }
}
