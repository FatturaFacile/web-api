// <copyright file="QmcInspectionPlanItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QmcInspectionPlanItem"/>.</summary>
public sealed class QmcInspectionPlanItemConfiguration : IEntityTypeConfiguration<QmcInspectionPlanItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QmcInspectionPlanItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qmc_inspection_plan_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PlanId);
        _ = builder.Property(e => e.CharacteristicCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.InspectionType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Unit).HasMaxLength(20);
        _ = builder.Property(e => e.Nominal).HasPrecision(18, 6);
        _ = builder.Property(e => e.Lsl).HasPrecision(18, 6);
        _ = builder.Property(e => e.Usl).HasPrecision(18, 6);
        _ = builder.Property(e => e.WarningMarginPct).HasPrecision(5, 2);
        _ = builder.Property(e => e.Severity).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.InstrumentType).HasMaxLength(80);
        _ = builder.Property(e => e.IsMandatory);
        _ = builder.Property(e => e.SortOrder);
        _ = builder.Property(e => e.MaxDefects);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.PlanId, e.CharacteristicCode }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.PlanId });
    }
}
