// <copyright file="CostAllocationRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CostAllocationRule"/> to the Laravel table "cost_allocation_rules".</summary>
public sealed class CostAllocationRuleConfiguration : IEntityTypeConfiguration<CostAllocationRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CostAllocationRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cost_allocation_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.SourceCostCenterId);
        _ = builder.Property(e => e.DriverType).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.StepOrder);
        _ = builder.Property(e => e.Recipients).HasSnakeCaseJsonConversion().IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.StepOrder });
    }
}
