// <copyright file="HrLeaveTypeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LeaveType"/> to the hr_leave_types table.</summary>
public sealed class HrLeaveTypeConfiguration : IEntityTypeConfiguration<LeaveType>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LeaveType> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_leave_types");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.IsPaid);
        _ = builder.Property(e => e.RequiresApproval);
        _ = builder.Property(e => e.RequiresAttachment);
        _ = builder.Property(e => e.AnnualEntitlementHours).HasPrecision(8, 2);
        _ = builder.Property(e => e.AccrualFrequency).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.MaxCarryoverHours).HasPrecision(8, 2);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
