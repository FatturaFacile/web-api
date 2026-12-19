// <copyright file="LmEntitlementPolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LmEntitlementPolicy"/> to the lm_leave_entitlement_policies table.</summary>
public sealed class LmEntitlementPolicyConfiguration : IEntityTypeConfiguration<LmEntitlementPolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LmEntitlementPolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lm_leave_entitlement_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.LeaveType).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.CcnlOrContractRef).HasMaxLength(120);
        _ = builder.Property(e => e.UnitMode).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.AnnualEntitlement).HasPrecision(8, 2);
        _ = builder.Property(e => e.AnnualEntitlementUnder20).HasPrecision(8, 2);
        _ = builder.Property(e => e.AnnualEntitlementOver50).HasPrecision(8, 2);
        _ = builder.Property(e => e.HoursPerWorkday).HasPrecision(5, 2);
        _ = builder.Property(e => e.AccrualFrequency).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ProrateByFte);
        _ = builder.Property(e => e.ProrateHireTermination);
        _ = builder.Property(e => e.MinDaysWorkedInMonthForAccrual);
        _ = builder.Property(e => e.MaxCarryOver).HasPrecision(8, 2);
        _ = builder.Property(e => e.ExpirationMonths);
        _ = builder.Property(e => e.Inps18MonthAlertEnabled);
        _ = builder.Property(e => e.RequiresApproval);
        _ = builder.Property(e => e.RequiresMedicalCertificate);
        _ = builder.Property(e => e.RequiresInpsPuc);
        _ = builder.Property(e => e.WaitingPeriodDays);
        _ = builder.Property(e => e.EmployerIndemnityPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.InsurerIndemnityPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.InsurerIndemnityPercentTier2).HasPrecision(5, 2);
        _ = builder.Property(e => e.ComportoMaxDays);
        _ = builder.Property(e => e.ComportoWindowMonths);
        _ = builder.Property(e => e.ChCurtailmentGraceMonths);
        _ = builder.Property(e => e.ChCurtailmentEnabled);
        _ = builder.Property(e => e.Legge104MonthlyDaysLimit).HasPrecision(5, 2);
        _ = builder.Property(e => e.IsPaid);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Country, e.LeaveType, e.IsActive });
    }
}
