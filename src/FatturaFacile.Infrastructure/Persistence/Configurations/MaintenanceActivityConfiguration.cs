// <copyright file="MaintenanceActivityConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MaintenanceActivity"/> to the Laravel table "eam_maintenance_activities".</summary>
public sealed class MaintenanceActivityConfiguration : IEntityTypeConfiguration<MaintenanceActivity>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MaintenanceActivity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_maintenance_activities");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WorkOrderId).IsRequired();
        _ = builder.Property(e => e.AssetId).IsRequired();
        _ = builder.Property(e => e.ActivityCode).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.ActivityType).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.PerformedBy);
        _ = builder.Property(e => e.DurationHours).HasPrecision(15, 2);
        _ = builder.Property(e => e.LaborCost).HasPrecision(19, 4);
        _ = builder.Property(e => e.SparePartsCost).HasPrecision(19, 4);
        _ = builder.Property(e => e.SparePartsConsumedJson);
        _ = builder.Property(e => e.Status).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<MaintenanceWorkOrder>().WithMany().HasForeignKey(e => e.WorkOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkOrderId });
    }
}
