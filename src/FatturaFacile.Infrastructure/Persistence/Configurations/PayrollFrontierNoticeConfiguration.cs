// <copyright file="PayrollFrontierNoticeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollFrontierNotice"/> to the payroll_frontier_notices table.</summary>
public sealed class PayrollFrontierNoticeConfiguration : IEntityTypeConfiguration<PayrollFrontierNotice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollFrontierNotice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_frontier_notices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Level).HasMaxLength(20);
        _ = builder.Property(e => e.RatioPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.Message).HasMaxLength(500);
        _ = builder.Property(e => e.SentBy);
        _ = builder.Property(e => e.SentAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.Year });
    }
}
