// <copyright file="SbcCpqQuoteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcCpqQuote"/> to "sbc_cpq_quotes". The tenant cascades on delete.
/// </summary>
public sealed class SbcCpqQuoteConfiguration : IEntityTypeConfiguration<SbcCpqQuote>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcCpqQuote> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_cpq_quotes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.ParentQuoteId).HasColumnName("parent_quote_id");
        _ = builder.Property(e => e.DossierId).HasColumnName("dossier_id");
        _ = builder.Property(e => e.OpportunityId).HasColumnName("opportunity_id");
        _ = builder.Property(e => e.QuoteNumber).HasColumnName("quote_number").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.VersionNumber).HasColumnName("version_number");
        _ = builder.Property(e => e.Title).HasColumnName("title").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ValidUntil).HasColumnName("valid_until");
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.PaymentTermsCode).HasColumnName("payment_terms_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Lines).HasColumnName("lines");
        _ = builder.Property(e => e.TotalNet).HasColumnName("total_net").HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalTax).HasColumnName("total_tax").HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalGross).HasColumnName("total_gross").HasPrecision(18, 2);
        _ = builder.Property(e => e.SignatureStandard).HasColumnName("signature_standard").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.SignatureStatus).HasColumnName("signature_status").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.SignatureAuditTrail).HasColumnName("signature_audit_trail");
        _ = builder.Property(e => e.ConvertedOrderId).HasColumnName("converted_order_id");
        _ = builder.Property(e => e.ConvertedInvoiceId).HasColumnName("converted_invoice_id");
        _ = builder.Property(e => e.Status).HasColumnName("status").HasMaxLength(255).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
