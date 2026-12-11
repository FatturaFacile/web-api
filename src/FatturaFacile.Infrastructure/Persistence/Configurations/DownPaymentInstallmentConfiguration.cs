// <copyright file="DownPaymentInstallmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DownPaymentInstallment"/> to the Laravel table "down_payment_schedule_installments".
/// </summary>
public sealed class DownPaymentInstallmentConfiguration : IEntityTypeConfiguration<DownPaymentInstallment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DownPaymentInstallment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("down_payment_schedule_installments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ChainId).IsRequired();
        _ = builder.Property(e => e.Sequence).IsRequired();
        _ = builder.Property(e => e.MilestoneLabel).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.TriggerType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.CalculationMode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Percentage).HasPrecision(7, 4);
        _ = builder.Property(e => e.AmountNet).HasPrecision(18, 2);
        _ = builder.Property(e => e.AmountVat).HasPrecision(18, 2);
        _ = builder.Property(e => e.AmountGross).HasPrecision(18, 2);
        _ = builder.Property(e => e.InstrumentType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.VatBreakdownJson);
        _ = builder.Property(e => e.LinkedDocumentId);
        _ = builder.Property(e => e.LinkedInvoiceId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DownPaymentChain>().WithMany().HasForeignKey(e => e.ChainId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.ChainId, e.Sequence }).IsUnique();
        _ = builder.HasIndex(e => e.Status);
    }
}
