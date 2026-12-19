// <copyright file="PayrollConstructionParameterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollConstructionParameter"/> to the payroll_construction_parameters table.</summary>
public sealed class PayrollConstructionParameterConfiguration : IEntityTypeConfiguration<PayrollConstructionParameter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollConstructionParameter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_construction_parameters");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AgreementCode).HasMaxLength(30);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.AnnualHours).HasPrecision(8, 2);
        _ = builder.Property(e => e.AccountingYearStartMonth);
        _ = builder.Property(e => e.MinimumWages);
        _ = builder.Property(e => e.Source).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.AgreementCode, e.ValidFrom });
    }
}
