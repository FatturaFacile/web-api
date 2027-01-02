// <copyright file="SelfBillingAgreementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps sp_self_billing_agreements.</summary>
public sealed class SelfBillingAgreementConfiguration : IEntityTypeConfiguration<SelfBillingAgreement>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SelfBillingAgreement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_self_billing_agreements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.AgreementNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.FiscalRegime).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.DocumentType).HasMaxLength(4);
        _ = builder.Property(e => e.SourceType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Frequency).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.EffectiveFrom);
        _ = builder.Property(e => e.EffectiveTo);
        _ = builder.Property(e => e.SeriesPrefix).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.SeriesNextNumber);
        _ = builder.Property(e => e.SeriesYear);
        _ = builder.Property(e => e.SeriesYearlyReset);
        _ = builder.Property(e => e.SeriesPadding);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.DocumentLanguage).HasMaxLength(5);
        _ = builder.Property(e => e.SupplierFiscalRegime).HasMaxLength(4);
        _ = builder.Property(e => e.DefaultVatRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.DefaultVatNature).HasMaxLength(5);
        _ = builder.Property(e => e.VatLegalReference).HasMaxLength(200);
        _ = builder.Property(e => e.PaymentTermsDays);
        _ = builder.Property(e => e.PaymentTermsCode).HasMaxLength(30);
        _ = builder.Property(e => e.AcceptanceSignedOn);
        _ = builder.Property(e => e.AcceptanceReference).HasMaxLength(100);
        _ = builder.Property(e => e.AcceptanceDocumentPath).HasMaxLength(500);
        _ = builder.Property(e => e.AcceptanceSource).HasMaxLength(10);
        _ = builder.Property(e => e.AcceptedAt);
        _ = builder.Property(e => e.AcceptedIp).HasMaxLength(45);
        _ = builder.Property(e => e.AcceptedUserAgent).HasMaxLength(255);
        _ = builder.Property(e => e.AcceptedPortalAccessId);
        _ = builder.Property(e => e.AcceptedByLabel).HasMaxLength(320);
        _ = builder.Property(e => e.SubmittedBy);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.DecidedBy);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.StatusReason).HasMaxLength(2000);
        _ = builder.Property(e => e.LastPeriodTo);
        _ = builder.Property(e => e.NextRunOn);
        _ = builder.Property(e => e.LastRunAt);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.AgreementNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.SeriesPrefix }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
