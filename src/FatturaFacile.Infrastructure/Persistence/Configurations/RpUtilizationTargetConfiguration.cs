// <copyright file="RpUtilizationTargetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ResourceCapacity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RpUtilizationTarget"/> to the rp_utilization_targets table.</summary>
public sealed class RpUtilizationTargetConfiguration : IEntityTypeConfiguration<RpUtilizationTarget>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RpUtilizationTarget> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rp_utilization_targets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.TargetPercent).HasPrecision(5, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.DepartmentId, e.CostCenterId });
    }
}
