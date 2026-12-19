// <copyright file="RosterShiftAssignmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RosterShiftAssignment"/> to the roster_shift_assignments table.</summary>
public sealed class RosterShiftAssignmentConfiguration : IEntityTypeConfiguration<RosterShiftAssignment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RosterShiftAssignment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("roster_shift_assignments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RosterSchedulePeriodId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.ShiftDate);
        _ = builder.Property(e => e.ShiftTemplateId);
        _ = builder.Property(e => e.StartAt);
        _ = builder.Property(e => e.EndAt);
        _ = builder.Property(e => e.RequiredRoleOrSkillId);
        _ = builder.Property(e => e.EstimatedLaborCost).HasPrecision(14, 2);
        _ = builder.Property(e => e.SurchargeBreakdownJson).HasColumnName("surcharge_breakdown");
        _ = builder.Property(e => e.ComplianceWarningsJson).HasColumnName("compliance_warnings");
        _ = builder.HasIndex(e => new { e.TenantId, e.RosterSchedulePeriodId, e.ShiftDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.StartAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.EndAt });
    }
}
