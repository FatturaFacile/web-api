// <copyright file="IndustrialCostCenterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="IndustrialCostCenter"/> to the Laravel table "industrial_cost_centers".</summary>
public sealed class IndustrialCostCenterConfiguration : IEntityTypeConfiguration<IndustrialCostCenter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<IndustrialCostCenter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("industrial_cost_centers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ParentId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(2000);
        _ = builder.Property(e => e.Category).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SubCategory).HasMaxLength(40);
        _ = builder.Property(e => e.AllocationOrder);
        _ = builder.Property(e => e.CapacityNormalHours).HasPrecision(18, 6);
        _ = builder.Property(e => e.CapacityPracticalHours).HasPrecision(18, 6);
        _ = builder.Property(e => e.FixedCostPool).HasPrecision(18, 4);
        _ = builder.Property(e => e.VariableCostPool).HasPrecision(18, 4);
        _ = builder.Property(e => e.KalkulatorischeDepreciationDelta).HasPrecision(18, 4);
        _ = builder.Property(e => e.KalkulatorischeInterestRate).HasPrecision(18, 6);
        _ = builder.Property(e => e.InvestedCapitalBase).HasPrecision(18, 4);
        _ = builder.Property(e => e.StandardHourlyRate).HasPrecision(18, 6);
        _ = builder.Property(e => e.MesMachineCenterId);
        _ = builder.Property(e => e.GlAccountPrefix).HasMaxLength(20);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasIndex(e => e.ParentId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
