// <copyright file="ManufacturingQualityPlanConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingQualityPlan"/>.</summary>
public sealed class ManufacturingQualityPlanConfiguration : IEntityTypeConfiguration<ManufacturingQualityPlan>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingQualityPlan> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_quality_plans");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PlanCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.InspectionType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ItemId).HasColumnName("mfg_item_id");
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.HasIndex(e => new { e.TenantId, e.PlanCode }).IsUnique();
    }
}
