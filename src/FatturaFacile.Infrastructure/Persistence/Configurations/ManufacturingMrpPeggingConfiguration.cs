// <copyright file="ManufacturingMrpPeggingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMrpPegging"/>.</summary>
public sealed class ManufacturingMrpPeggingConfiguration : IEntityTypeConfiguration<ManufacturingMrpPegging>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMrpPegging> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_mrp_peggings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PlannedOrderId);
        _ = builder.Property(e => e.DemandType).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.DemandReferenceId);
        _ = builder.Property(e => e.PeggedQuantity).HasPrecision(15, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.PlannedOrderId });
    }
}
