// <copyright file="PagoPaDebtPositionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PagoPaDebtPosition"/> to the pagopa_debt_positions table.</summary>
public sealed class PagoPaDebtPositionConfiguration : IEntityTypeConfiguration<PagoPaDebtPosition>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PagoPaDebtPosition> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pagopa_debt_positions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ConfigId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.Iuv).HasMaxLength(35).IsRequired();
        _ = builder.Property(e => e.NoticeNumber).HasMaxLength(18).IsRequired();
        _ = builder.Property(e => e.CbillCode).HasMaxLength(8);
        _ = builder.Property(e => e.Causale).HasMaxLength(140);
        _ = builder.Property(e => e.DebtorFiscalCode).HasMaxLength(16);
        _ = builder.Property(e => e.DebtorFullName).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.AmountCents);
        _ = builder.Property(e => e.PaidAmountCents);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.ValidityDate);
        _ = builder.Property(e => e.IsInstallmentPlan);
        _ = builder.Property(e => e.MultiBeneficiarySplits);
        _ = builder.Property(e => e.GpdSyncStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PaymentStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.AcaExternalId).HasMaxLength(120);
        _ = builder.Property(e => e.GpdPublishedAt);
        _ = builder.Property(e => e.AppIoMessageId).HasMaxLength(120);
        _ = builder.Property(e => e.AppIoNotifiedAt);
        _ = builder.Property(e => e.NoticePdfPath).HasMaxLength(255);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PagoPaIntermediaryConfig>().WithMany().HasForeignKey(e => e.ConfigId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(e => e.InvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.ConfigId, e.Iuv }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.InvoiceId });
        _ = builder.HasIndex(e => new { e.TenantId, e.GpdSyncStatus });
    }
}
