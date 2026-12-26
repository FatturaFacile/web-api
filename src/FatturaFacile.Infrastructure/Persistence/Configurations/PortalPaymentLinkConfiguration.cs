// <copyright file="PortalPaymentLinkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Portal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PortalPaymentLink"/> to "payment_links".
/// </summary>
public sealed class PortalPaymentLinkConfiguration : IEntityTypeConfiguration<PortalPaymentLink>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PortalPaymentLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payment_links");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InvoiceId).IsRequired();
        _ = builder.Property(e => e.Provider).HasMaxLength(PortalPaymentLink.ShortTextMaxLength).IsRequired();
        _ = builder.Property(e => e.PaymentMethod).HasMaxLength(PortalPaymentLink.ShortTextMaxLength);
        _ = builder.Property(e => e.ProviderReference).HasMaxLength(PortalPaymentLink.ShortTextMaxLength);
        _ = builder.Property(e => e.Url).HasMaxLength(PortalPaymentLink.UrlMaxLength);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(PortalPaymentLink.ShortTextMaxLength).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.PaidAt);
        _ = builder.Property(e => e.PaymentId);
        _ = builder.Property(e => e.ReviewReason).HasMaxLength(PortalPaymentLink.ReviewReasonMaxLength);
        _ = builder.HasIndex(e => new { e.TenantId, e.InvoiceId }).HasDatabaseName("ux_payment_links_open_invoice").IsUnique().HasFilter("status = 'open' AND deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Provider, e.ProviderReference });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.InvoiceId, e.Status });
    }
}
