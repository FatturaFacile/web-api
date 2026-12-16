// <copyright file="MaintenancePlanConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MaintenancePlan"/> to the Laravel table "eam_maintenance_plans".</summary>
public sealed class MaintenancePlanConfiguration : IEntityTypeConfiguration<MaintenancePlan>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MaintenancePlan> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_maintenance_plans");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId);
        _ = builder.Property(e => e.AssetClassId);
        _ = builder.Property(e => e.PlanCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.MaintenanceType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.TriggerType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.FrequencyDays);
        _ = builder.Property(e => e.MeterCode).HasMaxLength(40);
        _ = builder.Property(e => e.MeterIntervalUnits).HasPrecision(15, 2);
        _ = builder.Property(e => e.LastMeterReading).HasPrecision(15, 2);
        _ = builder.Property(e => e.NextDueMeter).HasPrecision(15, 2);
        _ = builder.Property(e => e.LeadTimeDays);
        _ = builder.Property(e => e.EstimatedDurationHours).HasPrecision(15, 2);
        _ = builder.Property(e => e.EstimatedCost).HasPrecision(15, 2);
        _ = builder.Property(e => e.LastExecutedDate);
        _ = builder.Property(e => e.NextDueDate);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.ChecklistJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssetClass>().WithMany().HasForeignKey(e => e.AssetClassId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.PlanCode }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.NextDueDate });
    }
}
