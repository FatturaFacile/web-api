// <copyright file="RecipientSettlementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.WithholdingRecipients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RecipientSettlement"/> to the fiscal_recipient_settlements table.</summary>
public sealed class RecipientSettlementConfiguration : IEntityTypeConfiguration<RecipientSettlement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RecipientSettlement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fiscal_recipient_settlements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RecipientProfileId);
        _ = builder.Property(e => e.InlNotificationId);
        _ = builder.Property(e => e.Regime).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(60);
        _ = builder.Property(e => e.ServiceDate);
        _ = builder.Property(e => e.PaymentDate);
        _ = builder.Property(e => e.TaxYear);
        _ = builder.Property(e => e.AccrualMonth).HasMaxLength(7).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.WithholdingRate).HasPrecision(8, 4);
        _ = builder.Property(e => e.GrossAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.FlatRateDeduction).HasPrecision(14, 2);
        _ = builder.Property(e => e.TaxableBase).HasPrecision(14, 2);
        _ = builder.Property(e => e.IrpefWithholding).HasPrecision(14, 2);
        _ = builder.Property(e => e.InpsBase).HasPrecision(14, 2);
        _ = builder.Property(e => e.InpsTotal).HasPrecision(14, 2);
        _ = builder.Property(e => e.InpsWorker).HasPrecision(14, 2);
        _ = builder.Property(e => e.InpsCompany).HasPrecision(14, 2);
        _ = builder.Property(e => e.StampDuty).HasPrecision(14, 2);
        _ = builder.Property(e => e.EnasarcoBase).HasPrecision(14, 2);
        _ = builder.Property(e => e.EnasarcoAgent).HasPrecision(14, 2);
        _ = builder.Property(e => e.EnasarcoCompany).HasPrecision(14, 2);
        _ = builder.Property(e => e.FirrAccrual).HasPrecision(14, 2);
        _ = builder.Property(e => e.AvsBase).HasPrecision(14, 2);
        _ = builder.Property(e => e.AvsEmployee).HasPrecision(14, 2);
        _ = builder.Property(e => e.AvsEmployer).HasPrecision(14, 2);
        _ = builder.Property(e => e.AcquisitionExpenses).HasPrecision(14, 2);
        _ = builder.Property(e => e.SourceTax).HasPrecision(14, 2);
        _ = builder.Property(e => e.NonTaxableAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.NetPayable).HasPrecision(14, 2);
        _ = builder.Property(e => e.CompanyCost).HasPrecision(14, 2);
        _ = builder.Property(e => e.NonTaxableCode).HasMaxLength(3);
        _ = builder.Property(e => e.CuCausal).HasMaxLength(3);
        _ = builder.Property(e => e.F24DueDate);
        _ = builder.Property(e => e.F24Lines);
        _ = builder.Property(e => e.UniemensRequired);
        _ = builder.Property(e => e.PaymentReference).HasMaxLength(120);
        _ = builder.Property(e => e.Breakdown);
        _ = builder.Property(e => e.Warnings);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.RecipientProfileId, e.TaxYear });
        _ = builder.HasIndex(e => new { e.TenantId, e.AccrualMonth });
        _ = builder.HasIndex(e => new { e.TenantId, e.PaymentDate });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RecipientProfile>().WithMany().HasForeignKey(e => e.RecipientProfileId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<OccasionalInlNotification>().WithMany().HasForeignKey(e => e.InlNotificationId).OnDelete(DeleteBehavior.SetNull);
    }
}
