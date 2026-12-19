// <copyright file="PayrollCollectiveAgreementLevelConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollCollectiveAgreementLevel"/> to the payroll_collective_agreement_levels table.</summary>
public sealed class PayrollCollectiveAgreementLevelConfiguration : IEntityTypeConfiguration<PayrollCollectiveAgreementLevel>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollCollectiveAgreementLevel> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_collective_agreement_levels");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AgreementId);
        _ = builder.Property(e => e.Level).HasMaxLength(30);
        _ = builder.Property(e => e.Description).HasMaxLength(255);
        _ = builder.Property(e => e.MonthlyMinimum).HasPrecision(12, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.AgreementId });
    }
}
