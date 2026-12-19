// <copyright file="PayrollFrontierYearConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollFrontierYear"/> to the payroll_frontier_years table.</summary>
public sealed class PayrollFrontierYearConfiguration : IEntityTypeConfiguration<PayrollFrontierYear>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollFrontierYear> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_frontier_years");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.NightsAway);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.Year }).IsUnique();
    }
}
