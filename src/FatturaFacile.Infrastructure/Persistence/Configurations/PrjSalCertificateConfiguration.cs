// <copyright file="PrjSalCertificateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjSalCertificate"/>.</summary>
public sealed class PrjSalCertificateConfiguration : IEntityTypeConfiguration<PrjSalCertificate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjSalCertificate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_sal_certificates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.BillingContractId);
        _ = builder.Property(e => e.SalNumber);
        _ = builder.Property(e => e.PeriodStartDate);
        _ = builder.Property(e => e.PeriodEndDate);
        _ = builder.Property(e => e.PreviousCompletionPercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.CumulativeCompletionPercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.CumulativeGrossEarnedValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.PreviousSalCumulativeBilled).HasPrecision(18, 4);
        _ = builder.Property(e => e.CurrentPeriodGrossSal).HasPrecision(18, 4);
        _ = builder.Property(e => e.AdvanceDeductionAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.GuaranteeRetentionWithheld).HasPrecision(18, 4);
        _ = builder.Property(e => e.InvoiceAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.NetBillableAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.IsFinal);
        _ = builder.Property(e => e.Status).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.CustomerApprovedAt);
        _ = builder.Property(e => e.CustomerApprovedBy).HasMaxLength(150);
        _ = builder.Property(e => e.SalesInvoiceId);
        _ = builder.Property(e => e.Notes).HasMaxLength(1000);
        _ = builder.HasIndex(e => new { e.BillingContractId, e.SalNumber });
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId });
    }
}
