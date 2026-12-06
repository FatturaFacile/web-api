// <copyright file="PurchaseOrderConfirmationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the supplier order confirmations of the procurement module.
/// </summary>
public sealed class PurchaseOrderConfirmationConfiguration : IEntityTypeConfiguration<PurchaseOrderConfirmation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseOrderConfirmation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_order_confirmations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.PurchaseOrderId).IsRequired();
        _ = builder.Property(c => c.ConfirmationNumber).HasMaxLength(PurchaseOrderConfirmation.NumberMaxLength).IsRequired();
        _ = builder.Property(c => c.ConfirmedAt);
        _ = builder.Property(c => c.ConfirmedBy);
        _ = builder.Property(c => c.HasVariance);
        _ = builder.Property(c => c.RequiresReview);
        _ = builder.Property(c => c.PriceVarianceTotal).HasPrecision(18, 2);
        _ = builder.Property(c => c.QuantityVarianceTotal).HasPrecision(18, 4);
        _ = builder.Property(c => c.Notes);
        _ = builder.Property(c => c.ReviewStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(c => c.PromisedDeliveryDate);
        _ = builder.Property(c => c.PriceApplied);
        _ = builder.Property(c => c.AppliedAt);
        _ = builder.Property(c => c.ReviewedBy);
        _ = builder.Property(c => c.ReviewedAt);
        _ = builder.Property(c => c.ReviewNotes);
        _ = builder.Property(c => c.RejectionReason);
        _ = builder.Ignore(c => c.IsPending);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrder>().WithMany().HasForeignKey(c => c.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.PurchaseOrderId, c.ReviewStatus });
    }
}
