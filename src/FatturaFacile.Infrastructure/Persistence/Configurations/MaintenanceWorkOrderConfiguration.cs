// <copyright file="MaintenanceWorkOrderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MaintenanceWorkOrder"/> to the Laravel table "eam_maintenance_work_orders".</summary>
public sealed class MaintenanceWorkOrderConfiguration : IEntityTypeConfiguration<MaintenanceWorkOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MaintenanceWorkOrder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_maintenance_work_orders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId).IsRequired();
        _ = builder.Property(e => e.PlanId);
        _ = builder.Property(e => e.WorkOrderNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.MaintenanceType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Priority).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ApprovalStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.IsLocked);
        _ = builder.Property(e => e.ScheduledDate);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.CancelledAt);
        _ = builder.Property(e => e.DowntimeStartedAt);
        _ = builder.Property(e => e.DowntimeEndedAt);
        _ = builder.Property(e => e.DowntimeHours).HasPrecision(15, 2);
        _ = builder.Property(e => e.EstimatedCost).HasPrecision(15, 2);
        _ = builder.Property(e => e.LaborCost).HasPrecision(15, 2);
        _ = builder.Property(e => e.PartsCost).HasPrecision(15, 2);
        _ = builder.Property(e => e.ExternalServiceCost).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalCost).HasPrecision(15, 2);
        _ = builder.Property(e => e.CapitalizeAsUpgrade);
        _ = builder.Property(e => e.ConditionAfterMaintenance).HasMaxLength(40);
        _ = builder.Property(e => e.MeterReadingAtCompletion).HasPrecision(15, 2);
        _ = builder.Property(e => e.AssignedTechnicianId);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.ProblemDescription).HasMaxLength(5000);
        _ = builder.Property(e => e.ResolutionNotes).HasMaxLength(5000);
        _ = builder.Property(e => e.PartsConsumedJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<MaintenancePlan>().WithMany().HasForeignKey(e => e.PlanId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkOrderNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ScheduledDate });
    }
}
