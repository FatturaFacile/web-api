// <copyright file="QmcInspectionPlanConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QmcInspectionPlan"/>.</summary>
public sealed class QmcInspectionPlanConfiguration : IEntityTypeConfiguration<QmcInspectionPlan>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QmcInspectionPlan> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qmc_inspection_plans");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Revision);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Scope).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ItemId);
        _ = builder.Property(e => e.ItemCategory).HasMaxLength(120);
        _ = builder.Property(e => e.ProductionOrderId);
        _ = builder.Property(e => e.ProductionOrderReference).HasMaxLength(80);
        _ = builder.Property(e => e.Standards).HasMaxLength(500);
        _ = builder.Property(e => e.SamplingMethod).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.AqlLevel).HasMaxLength(20);
        _ = builder.Property(e => e.SampleSize);
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.PreviousRevisionId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code, e.Revision }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.Scope });
    }
}
