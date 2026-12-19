// <copyright file="PayrollCollectiveAgreementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollCollectiveAgreement"/> to the payroll_collective_agreements table.</summary>
public sealed class PayrollCollectiveAgreementConfiguration : IEntityTypeConfiguration<PayrollCollectiveAgreement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollCollectiveAgreement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_collective_agreements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(30);
        _ = builder.Property(e => e.Name).HasMaxLength(255);
        _ = builder.Property(e => e.WeeklyHours).HasPrecision(5, 2);
        _ = builder.Property(e => e.Installments);
        _ = builder.Property(e => e.FourteenthMonth);
        _ = builder.Property(e => e.EmployerInpsRatePercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
    }
}
