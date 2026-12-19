// <copyright file="PayrollAnnualParameterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollAnnualParameter"/> to the payroll_annual_parameters table.</summary>
public sealed class PayrollAnnualParameterConfiguration : IEntityTypeConfiguration<PayrollAnnualParameter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollAnnualParameter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_annual_parameters");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Country).HasMaxLength(2);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Parameters);
        _ = builder.Property(e => e.LegalReference).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.Country, e.Year }).IsUnique();
    }
}
