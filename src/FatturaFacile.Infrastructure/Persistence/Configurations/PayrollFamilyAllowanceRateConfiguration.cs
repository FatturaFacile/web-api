// <copyright file="PayrollFamilyAllowanceRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollFamilyAllowanceRate"/> to the payroll_family_allowance_rates table.</summary>
public sealed class PayrollFamilyAllowanceRateConfiguration : IEntityTypeConfiguration<PayrollFamilyAllowanceRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollFamilyAllowanceRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_family_allowance_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Canton).HasMaxLength(2);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ChildAllowance).HasPrecision(12, 2);
        _ = builder.Property(e => e.EducationAllowance).HasPrecision(12, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Canton, e.ValidFrom });
    }
}
