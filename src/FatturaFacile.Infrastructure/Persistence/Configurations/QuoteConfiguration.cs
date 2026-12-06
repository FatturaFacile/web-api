// <copyright file="QuoteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Quote"/> to "quotes". The price list, the discount policy and the workflow instance have no foreign
/// key: those tables are owned by other slices.
/// </summary>
public sealed class QuoteConfiguration : IEntityTypeConfiguration<Quote>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Quote> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("quotes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Ignore(q => q.IsOpen);
        _ = builder.Ignore(q => q.IsSigned);

        _ = builder.Property(q => q.TenantId);
        _ = builder.Property(q => q.ContactId).IsRequired();
        _ = builder.Property(q => q.QuoteNumber).HasMaxLength(Quote.ShortTextMaxLength).IsRequired();
        _ = builder.Property(q => q.Date);
        _ = builder.Property(q => q.ValidUntil);
        _ = builder.Property(q => q.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(q => q.Subtotal).HasPrecision(18, 2);
        _ = builder.Property(q => q.DiscountAmount).HasPrecision(18, 2);
        _ = builder.Property(q => q.TotalNet).HasPrecision(18, 2);
        _ = builder.Property(q => q.TotalTax).HasPrecision(18, 2);
        _ = builder.Property(q => q.TotalGross).HasPrecision(18, 2);
        _ = builder.Property(q => q.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(q => q.Notes);
        _ = builder.Property(q => q.CustomText);
        _ = builder.Property(q => q.SignatureData);
        _ = builder.Property(q => q.SignedAt);
        _ = builder.Property(q => q.SignedBy).HasMaxLength(Quote.ShortTextMaxLength);
        _ = builder.Property(q => q.DiscountPolicyId);
        _ = builder.Property(q => q.PriceListId);
        _ = builder.Property(q => q.PaymentTerms).HasMaxLength(Quote.ShortTextMaxLength);
        _ = builder.Property(q => q.ShippingTerms).HasMaxLength(Quote.ShortTextMaxLength);
        _ = builder.Property(q => q.RevisionNumber);
        _ = builder.Property(q => q.WorkflowInstanceId);
        _ = builder.Property(q => q.ApprovedBy);
        _ = builder.Property(q => q.ApprovedAt);
        _ = builder.Property(q => q.ConvertedToOrderId);
        _ = builder.Property(q => q.RevisionOfQuoteId);
        _ = builder.Property(q => q.SupersededAt);
        _ = builder.Property(q => q.QuoteGroupUuid);
        _ = builder.Property(q => q.IsCurrentRevision);
        _ = builder.Property(q => q.RevisionNotes);
        _ = builder.Property(q => q.AllowOptionalSelection);
        _ = builder.Property(q => q.Locale).HasMaxLength(10);
        _ = builder.Property(q => q.PrintTemplateId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(q => q.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(q => q.ContactId).OnDelete(DeleteBehavior.Cascade);

        _ = builder.HasIndex(q => q.QuoteNumber);
        _ = builder.HasIndex(q => q.Status);
        _ = builder.HasIndex(q => q.QuoteGroupUuid);
        _ = builder.HasIndex(q => new { q.TenantId, q.Date });
        _ = builder.HasIndex(q => new { q.TenantId, q.Status });
    }
}
