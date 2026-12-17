// <copyright file="ManufacturingEdgeGatewayConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingEdgeGateway"/>.</summary>
public sealed class ManufacturingEdgeGatewayConfiguration : IEntityTypeConfiguration<ManufacturingEdgeGateway>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingEdgeGateway> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_edge_gateways");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.SecretProtected).HasMaxLength(2000).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.LastSeenAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Name });
    }
}
