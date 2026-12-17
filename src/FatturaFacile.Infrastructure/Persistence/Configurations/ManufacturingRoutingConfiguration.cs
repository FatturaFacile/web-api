// <copyright file="ManufacturingRoutingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingRouting"/>.</summary>
public sealed class ManufacturingRoutingConfiguration : IEntityTypeConfiguration<ManufacturingRouting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingRouting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_routings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RoutingNumber).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.ItemId);
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Revision).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.IsDefault);
        _ = builder.Property(e => e.EffectiveFrom);
        _ = builder.Property(e => e.EffectiveTo);
        _ = builder.Property(e => e.Notes).HasMaxLength(5000);
        _ = builder.Property(e => e.BomId);
        _ = builder.HasIndex(e => new { e.TenantId, e.RoutingNumber, e.Revision }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.ItemId });
    }
}
