// <copyright file="RpCapacitySnapshotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ResourceCapacity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RpCapacitySnapshot"/> to the rp_resource_capacity_snapshots table.</summary>
public sealed class RpCapacitySnapshotConfiguration : IEntityTypeConfiguration<RpCapacitySnapshot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RpCapacitySnapshot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rp_resource_capacity_snapshots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.WeekStartDate);
        _ = builder.Property(e => e.ContractualHours).HasPrecision(9, 2);
        _ = builder.Property(e => e.LeaveAndHolidayHours).HasPrecision(9, 2);
        _ = builder.Property(e => e.NetAvailableHours).HasPrecision(9, 2);
        _ = builder.Property(e => e.BillableBookedHours).HasPrecision(9, 2);
        _ = builder.Property(e => e.BillableCommittedHours).HasPrecision(9, 2);
        _ = builder.Property(e => e.InternalBookedHours).HasPrecision(9, 2);
        _ = builder.Property(e => e.TentativeBookedHours).HasPrecision(9, 2);
        _ = builder.Property(e => e.UtilizationRatePercent).HasPrecision(7, 2);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.ComputedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.WeekStartDate }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.WeekStartDate });
    }
}
