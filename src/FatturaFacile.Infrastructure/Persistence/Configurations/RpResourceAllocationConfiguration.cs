// <copyright file="RpResourceAllocationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ResourceCapacity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RpResourceAllocation"/> to the rp_resource_allocations table.</summary>
public sealed class RpResourceAllocationConfiguration : IEntityTypeConfiguration<RpResourceAllocation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RpResourceAllocation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rp_resource_allocations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.WbsNodeId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.RoleId);
        _ = builder.Property(e => e.BookingType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.AllocatedHoursPerDay).HasPrecision(5, 2);
        _ = builder.Property(e => e.TotalAllocatedHours).HasPrecision(9, 2);
        _ = builder.Property(e => e.IsBillable);
        _ = builder.Property(e => e.CrmOpportunityId);
        _ = builder.Property(e => e.IsOverloaded);
        _ = builder.Property(e => e.PeakLoadPercent).HasPrecision(7, 2);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.Property(e => e.ConvertedToHardAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.StartDate, e.EndDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId });
    }
}
