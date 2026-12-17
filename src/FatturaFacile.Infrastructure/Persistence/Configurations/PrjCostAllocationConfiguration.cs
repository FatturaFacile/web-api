// <copyright file="PrjCostAllocationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjCostAllocation"/>.</summary>
public sealed class PrjCostAllocationConfiguration : IEntityTypeConfiguration<PrjCostAllocation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjCostAllocation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_cost_allocations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.CostEntryId);
        _ = builder.Property(e => e.TaskId);
        _ = builder.Property(e => e.AllocationPercentage).HasPrecision(7, 2);
        _ = builder.Property(e => e.AllocatedAmount).HasPrecision(18, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.CostEntryId });
    }
}
