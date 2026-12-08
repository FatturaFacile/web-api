// <copyright file="RfqBidConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RfqBid"/> to "procurement_supplier_quotes".
/// </summary>
public sealed class RfqBidConfiguration : IEntityTypeConfiguration<RfqBid>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RfqBid> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("procurement_supplier_quotes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(b => b.TenantId);
        _ = builder.Property(b => b.InvitationId);
        _ = builder.Property(b => b.QuoteReference).HasMaxLength(100);
        _ = builder.Property(b => b.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(b => b.ExchangeRateToRfq).HasPrecision(18, 6);
        _ = builder.Property(b => b.Incoterms).HasMaxLength(16);
        _ = builder.Property(b => b.ShippingCost).HasPrecision(18, 4);
        _ = builder.Property(b => b.CustomsDutyPercent).HasPrecision(18, 4);
        _ = builder.Property(b => b.InsuranceCost).HasPrecision(18, 4);
        _ = builder.Property(b => b.OtherLandedCharges).HasPrecision(18, 4);
        _ = builder.Property(b => b.FinancingCost).HasPrecision(18, 4);
        _ = builder.Property(b => b.TotalCostOfOwnership).HasPrecision(18, 4);
        _ = builder.Property(b => b.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(b => b.TotalAmount).HasPrecision(15, 2);
        _ = builder.Property(b => b.TotalNetAmount).HasPrecision(18, 4);
        _ = builder.Property(b => b.TotalLandedCost).HasPrecision(18, 4);
        _ = builder.Property(b => b.WeightedOverallScore).HasPrecision(5, 2);
        _ = builder.Property(b => b.Notes);
        _ = builder.Property(b => b.SubmittedIpAddress).HasMaxLength(45);
        _ = builder.Property(b => b.SubmittedUserAgent).HasMaxLength(500);
        _ = builder.Property(b => b.QuoteAttachmentFileName).HasMaxLength(255);
        _ = builder.Property(b => b.QuoteAttachmentPath).HasMaxLength(500);
        _ = builder.Property(b => b.QuoteAttachmentSha256).HasMaxLength(64);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(b => b.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Rfq>().WithMany().HasForeignKey(b => b.RfqId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(b => new { b.RfqId, b.SupplierId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(b => b.InvitationId);
    }
}
