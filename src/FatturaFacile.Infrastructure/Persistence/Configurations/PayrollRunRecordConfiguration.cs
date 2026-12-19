// <copyright file="PayrollRunRecordConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollRunRecord"/> to the payroll_runs table.</summary>
public sealed class PayrollRunRecordConfiguration : IEntityTypeConfiguration<PayrollRunRecord>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollRunRecord> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Month);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.HasIndex(e => new { e.TenantId, e.Year, e.Month });
    }
}
