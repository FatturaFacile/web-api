// <copyright file="ManufacturingRoutingStepComponentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingRoutingStepComponent"/>.</summary>
public sealed class ManufacturingRoutingStepComponentConfiguration : IEntityTypeConfiguration<ManufacturingRoutingStepComponent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingRoutingStepComponent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_routing_step_components");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.OperationId);
        _ = builder.Property(e => e.BomComponentId);
        _ = builder.Property(e => e.BackflushOnCompletion);
        _ = builder.Property(e => e.Notes).HasMaxLength(1000);
        _ = builder.HasIndex(e => new { e.TenantId, e.OperationId });
    }
}
