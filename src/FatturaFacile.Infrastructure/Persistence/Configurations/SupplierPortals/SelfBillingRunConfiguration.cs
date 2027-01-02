// <copyright file="SelfBillingRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps sp_self_billing_runs.</summary>
public sealed class SelfBillingRunConfiguration : IEntityTypeConfiguration<SelfBillingRun>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SelfBillingRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_self_billing_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AgreementId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.Trigger).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.FiscalRegime).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.DocumentType).HasMaxLength(4);
        _ = builder.Property(e => e.SourceType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PeriodFrom);
        _ = builder.Property(e => e.PeriodTo);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.DocumentLanguage).HasMaxLength(5);
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(20);
        _ = builder.Property(e => e.DocumentDate);
        _ = builder.Property(e => e.SequenceYear);
        _ = builder.Property(e => e.SequenceNumber);
        _ = builder.Property(e => e.LineCount);
        _ = builder.Property(e => e.TotalNet).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalTax).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalGross).HasPrecision(18, 2);
        _ = builder.Property(e => e.VatBreakdown).IsRequired();
        _ = builder.Property(e => e.PaymentReference).HasMaxLength(40);
        _ = builder.Property(e => e.PaymentDueDate);
        _ = builder.Property(e => e.XmlPath).HasMaxLength(500);
        _ = builder.Property(e => e.PdfPath).HasMaxLength(500);
        _ = builder.Property(e => e.JsonPath).HasMaxLength(500);
        _ = builder.Property(e => e.XmlSha256).HasMaxLength(64);
        _ = builder.Property(e => e.PdfSha256).HasMaxLength(64);
        _ = builder.Property(e => e.GenerationCount);
        _ = builder.Property(e => e.SdiFileName).HasMaxLength(60);
        _ = builder.Property(e => e.SdiProgressive).HasMaxLength(10);
        _ = builder.Property(e => e.SdiIdentifier).HasMaxLength(100);
        _ = builder.Property(e => e.SdiStatus).HasMaxLength(20);
        _ = builder.Property(e => e.SdiSentAt);
        _ = builder.Property(e => e.SdiOutcomeAt);
        _ = builder.Property(e => e.SdiError).HasMaxLength(1000);
        _ = builder.Property(e => e.GeneratedAt);
        _ = builder.Property(e => e.GeneratedBy);
        _ = builder.Property(e => e.IssuedAt);
        _ = builder.Property(e => e.IssuedBy);
        _ = builder.Property(e => e.CancelledAt);
        _ = builder.Property(e => e.CancelledBy);
        _ = builder.Property(e => e.CancelReason).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.DocumentNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.AgreementId });
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
