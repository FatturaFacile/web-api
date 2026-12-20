// <copyright file="PayrollPayslipLinkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollPayslipLink"/>.</summary>
public sealed class PayrollPayslipLinkConfiguration : IEntityTypeConfiguration<PayrollPayslipLink>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollPayslipLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_payslip_links");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PayslipId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.TokenHash).HasMaxLength(64);
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.Property(e => e.OpenedAt);
        _ = builder.Property(e => e.FailedAttempts);
        _ = builder.HasIndex(e => e.TokenHash).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.PayslipId });
    }
}
