// <copyright file="PayrollShortTimeCaseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollShortTimeCase"/> to the payroll_short_time_cases table.</summary>
public sealed class PayrollShortTimeCaseConfiguration : IEntityTypeConfiguration<PayrollShortTimeCase>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollShortTimeCase> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_short_time_cases");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Kind).HasMaxLength(20);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.Cause).HasMaxLength(2000);
        _ = builder.Property(e => e.NotifiedOn);
        _ = builder.Property(e => e.IsUrgent);
        _ = builder.Property(e => e.StartsOn);
        _ = builder.Property(e => e.EndsOn);
        _ = builder.Property(e => e.AuthorityReference).HasMaxLength(120);
        _ = builder.HasIndex(e => new { e.TenantId, e.StartsOn });
    }
}
