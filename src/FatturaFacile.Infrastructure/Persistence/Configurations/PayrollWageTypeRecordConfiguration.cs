// <copyright file="PayrollWageTypeRecordConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollWageTypeRecord"/>.</summary>
public sealed class PayrollWageTypeRecordConfiguration : IEntityTypeConfiguration<PayrollWageTypeRecord>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollWageTypeRecord> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_wage_types");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(6);
        _ = builder.Property(e => e.Name).HasMaxLength(255);
        _ = builder.Property(e => e.Kind).HasMaxLength(30);
        _ = builder.Property(e => e.SubjectToAhv);
        _ = builder.Property(e => e.SubjectToAlv);
        _ = builder.Property(e => e.SubjectToUvg);
        _ = builder.Property(e => e.SubjectToKtg);
        _ = builder.Property(e => e.SubjectToBvg);
        _ = builder.Property(e => e.SubjectToWithholdingTax);
        _ = builder.Property(e => e.IsIrregular);
        _ = builder.Property(e => e.CertificateBox).HasMaxLength(10);
        _ = builder.Property(e => e.SortOrder);
        _ = builder.Property(e => e.IsSystem);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
    }
}
