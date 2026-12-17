// <copyright file="QmcPlanExtensionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QmcPlanExtension"/>.</summary>
public sealed class QmcPlanExtensionConfiguration : IEntityTypeConfiguration<QmcPlanExtension>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QmcPlanExtension> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qmc_plan_extensions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PlanId);
        _ = builder.Property(e => e.RecurrenceUnit).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.RecurrenceInterval);
        _ = builder.Property(e => e.SafetyInstructions).HasMaxLength(10000);
        _ = builder.Property(e => e.LotoRequired);
        _ = builder.Property(e => e.RequiredSkills);
        _ = builder.Property(e => e.Strategy).HasMaxLength(12).IsRequired();
        _ = builder.HasIndex(e => e.PlanId).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Strategy });
    }
}
