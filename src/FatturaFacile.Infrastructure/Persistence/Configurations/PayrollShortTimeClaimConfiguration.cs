// <copyright file="PayrollShortTimeClaimConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollShortTimeClaim"/> to the payroll_short_time_claims table.</summary>
public sealed class PayrollShortTimeClaimConfiguration : IEntityTypeConfiguration<PayrollShortTimeClaim>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollShortTimeClaim> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_short_time_claims");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CaseId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Month);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.TotalLostHours).HasPrecision(12, 2);
        _ = builder.Property(e => e.TotalCompensation).HasPrecision(18, 2);
        _ = builder.Property(e => e.AppliedAt);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.ReimbursedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ReimbursedOn);
        _ = builder.HasIndex(e => new { e.TenantId, e.CaseId });
    }
}
