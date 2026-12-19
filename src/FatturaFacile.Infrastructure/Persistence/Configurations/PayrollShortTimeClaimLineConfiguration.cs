// <copyright file="PayrollShortTimeClaimLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollShortTimeClaimLine"/> to the payroll_short_time_claim_lines table.</summary>
public sealed class PayrollShortTimeClaimLineConfiguration : IEntityTypeConfiguration<PayrollShortTimeClaimLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollShortTimeClaimLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_short_time_claim_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ClaimId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.TargetHours).HasPrecision(12, 2);
        _ = builder.Property(e => e.WorkedHours).HasPrecision(12, 2);
        _ = builder.Property(e => e.AbsenceHours).HasPrecision(12, 2);
        _ = builder.Property(e => e.OvertimeHours).HasPrecision(12, 2);
        _ = builder.Property(e => e.RegularAllowances).HasPrecision(18, 2);
        _ = builder.Property(e => e.Consented);
        _ = builder.Property(e => e.InsuredSalary).HasPrecision(18, 2);
        _ = builder.Property(e => e.LostHours).HasPrecision(12, 2);
        _ = builder.Property(e => e.HourlyWage).HasPrecision(18, 4);
        _ = builder.Property(e => e.Compensation).HasPrecision(18, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.ClaimId });
    }
}
