// <copyright file="CmmsPlanDetailConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CmmsPlanDetail"/>.</summary>
public sealed class CmmsPlanDetailConfiguration : IEntityTypeConfiguration<CmmsPlanDetail>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CmmsPlanDetail> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cmms_plan_details");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PlanId).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.Property(e => e.TimeInterval);
        _ = builder.Property(e => e.TimeUnit).HasMaxLength(20);
        _ = builder.Property(e => e.ToleranceDays);
        _ = builder.Property(e => e.DurationMinutes);
        _ = builder.Property(e => e.Priority).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RequiredSkills);
        _ = builder.Property(e => e.SafetyInstructions).HasMaxLength(5000);
        _ = builder.Property(e => e.LotoProcedure).HasMaxLength(5000);
        _ = builder.Property(e => e.AnchorDate);
        _ = builder.Property(e => e.LastGeneratedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<MaintenancePlan>().WithMany().HasForeignKey(e => e.PlanId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.PlanId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
