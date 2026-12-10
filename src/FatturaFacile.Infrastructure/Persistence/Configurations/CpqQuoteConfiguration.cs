// <copyright file="CpqQuoteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Quoting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CpqQuote"/> to "cpq_quotes". The tenant cascades on delete; the number is unique in the company and the
/// public link hash, the sales order and the invoice identify at most one revision.
/// </summary>
public sealed class CpqQuoteConfiguration : IEntityTypeConfiguration<CpqQuote>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CpqQuote> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cpq_quotes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(q => q.TenantId);
        _ = builder.Property(q => q.RootQuoteId);
        _ = builder.Property(q => q.ParentQuoteId);
        _ = builder.Property(q => q.QuoteNumber).HasMaxLength(CpqQuote.QuoteNumberMaxLength).IsRequired();
        _ = builder.Property(q => q.NumberPrefix).HasMaxLength(12).IsRequired();
        _ = builder.Property(q => q.NumberYear);
        _ = builder.Property(q => q.NumberSequence);
        _ = builder.Property(q => q.Revision);
        _ = builder.Property(q => q.Status).HasMaxLength(24).IsRequired();
        _ = builder.Property(q => q.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(q => q.Locale).HasMaxLength(8).IsRequired();
        _ = builder.Property(q => q.ContactId);
        _ = builder.Property(q => q.SalesRepId);
        _ = builder.Property(q => q.CustomerName).HasMaxLength(CpqQuote.CustomerMaxLength);
        _ = builder.Property(q => q.CustomerEmail).HasMaxLength(CpqQuote.CustomerMaxLength);
        _ = builder.Property(q => q.CustomerPhone).HasMaxLength(40);
        _ = builder.Property(q => q.BillingAddress);
        _ = builder.Property(q => q.ShippingAddress);
        _ = builder.Property(q => q.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(q => q.ExchangeRate).HasPrecision(18, 8);
        _ = builder.Property(q => q.ValidUntil);
        _ = builder.Property(q => q.PaymentTerms).HasMaxLength(120);
        _ = builder.Property(q => q.Incoterms).HasMaxLength(12);
        _ = builder.Property(q => q.CoverLetter);
        _ = builder.Property(q => q.TermsAndConditions);
        _ = builder.Property(q => q.HeaderDiscountPercent).HasPrecision(7, 4);
        _ = builder.Property(q => q.MinMarginPercent).HasPrecision(7, 4);
        _ = builder.Property(q => q.RequiresApproval);
        _ = builder.Property(q => q.AutoConvert);
        _ = builder.Property(q => q.AutoConvertTarget).HasMaxLength(16);
        _ = builder.Property(q => q.SignatureLevel).HasMaxLength(16).IsRequired();
        _ = builder.Property(q => q.TotalNet).HasPrecision(18, 2);
        _ = builder.Property(q => q.TotalTax).HasPrecision(18, 2);
        _ = builder.Property(q => q.TotalGross).HasPrecision(18, 2);
        _ = builder.Property(q => q.TotalCost).HasPrecision(18, 2);
        _ = builder.Property(q => q.MarginPercent).HasPrecision(9, 4);
        _ = builder.Property(q => q.FrozenSnapshot);
        _ = builder.Property(q => q.SnapshotHash).HasMaxLength(64);
        _ = builder.Property(q => q.PublicTokenHash).HasMaxLength(64);
        _ = builder.Property(q => q.PublicPinHash).HasMaxLength(255);
        _ = builder.Property(q => q.PublicExpiresAt);
        _ = builder.Property(q => q.IssuedAt);
        _ = builder.Property(q => q.ViewedAt);
        _ = builder.Property(q => q.AcceptedAt);
        _ = builder.Property(q => q.RejectedAt);
        _ = builder.Property(q => q.RejectionReason);
        _ = builder.Property(q => q.CustomerSelections);
        _ = builder.Property(q => q.SignedDocumentPath).HasMaxLength(255);
        _ = builder.Property(q => q.SignedDocumentHash).HasMaxLength(64);
        _ = builder.Property(q => q.AuditCertificatePath).HasMaxLength(255);
        _ = builder.Property(q => q.AuditCertificateHash).HasMaxLength(64);
        _ = builder.Property(q => q.ConvertedSalesOrderId);
        _ = builder.Property(q => q.ConvertedInvoiceId);
        _ = builder.Ignore(q => q.IsFrozen);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(q => q.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(q => new { q.TenantId, q.QuoteNumber }).IsUnique();
        _ = builder.HasIndex(q => new { q.TenantId, q.Status });
        _ = builder.HasIndex(q => new { q.TenantId, q.ValidUntil });
        _ = builder.HasIndex(q => q.RootQuoteId);
        _ = builder.HasIndex(q => q.ContactId);
        _ = builder.HasIndex(q => q.SalesRepId);
        _ = builder.HasIndex(q => q.PublicTokenHash).IsUnique();
        _ = builder.HasIndex(q => q.ConvertedSalesOrderId).IsUnique();
        _ = builder.HasIndex(q => q.ConvertedInvoiceId).IsUnique();
    }
}
