// <copyright file="TaxSwissInstallmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxSwissInstallment"/> to the tpc_swiss_installments table.</summary>
public sealed class TaxSwissInstallmentConfiguration : IEntityTypeConfiguration<TaxSwissInstallment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxSwissInstallment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tpc_swiss_installments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ScheduleId);
        _ = builder.Property(e => e.InstallmentNumber);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.PaymentDate);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.QrBillPayload).HasMaxLength(2000);
        _ = builder.Property(e => e.QrBillReference).HasMaxLength(40);
        _ = builder.Property(e => e.QrBillReferenceType).HasMaxLength(4);
        _ = builder.Property(e => e.QrBillCreditorName).HasMaxLength(140);
        _ = builder.Property(e => e.QrBillIban).HasMaxLength(34);
        _ = builder.Property(e => e.QrBillCurrency).HasMaxLength(3);
        _ = builder.Property(e => e.BilledAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.PaidAmount).HasPrecision(15, 2);
        _ = builder.HasOne<TaxSwissSchedule>().WithMany().HasForeignKey(e => e.ScheduleId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.ScheduleId, e.InstallmentNumber }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
