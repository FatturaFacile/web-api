// <copyright file="CustomerSdsDeliveryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomerSdsDelivery"/>.</summary>
public sealed class CustomerSdsDeliveryConfiguration : IEntityTypeConfiguration<CustomerSdsDelivery>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomerSdsDelivery> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customer_sds_deliveries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TriggerType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DispatchChannel).HasMaxLength(5).IsRequired();
        _ = builder.Property(e => e.LanguageSent).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.SdsSha256Snapshot).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.DeliveryStatus).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.SourceDocumentType).HasMaxLength(20);
        _ = builder.Property(e => e.RecipientEmail).HasMaxLength(255);
        _ = builder.Property(e => e.RecipientPec).HasMaxLength(255);
        _ = builder.Property(e => e.ProviderMessageId).HasMaxLength(255);
        _ = builder.Property(e => e.ErrorMessage).HasMaxLength(500);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.SdsDocumentRevisionId);
        _ = builder.Property(e => e.SourceDocumentId);
        _ = builder.Property(e => e.SentAt);
        _ = builder.Property(e => e.DeliveredAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.ProductId });
        _ = builder.HasIndex(e => new { e.SdsDocumentRevisionId, e.CustomerId });
    }
}
