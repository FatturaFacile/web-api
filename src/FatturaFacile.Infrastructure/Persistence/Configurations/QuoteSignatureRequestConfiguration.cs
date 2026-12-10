// <copyright file="QuoteSignatureRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="QuoteSignatureRequest"/> to "quote_signature_requests".
/// </summary>
public sealed class QuoteSignatureRequestConfiguration : IEntityTypeConfiguration<QuoteSignatureRequest>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<QuoteSignatureRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("quote_signature_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Ignore(r => r.IsPending);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.QuoteId).IsRequired();
        _ = builder.Property(r => r.TokenHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(r => r.Locale).HasMaxLength(10).IsRequired();
        _ = builder.Property(r => r.ExpiresAt);
        _ = builder.Property(r => r.RevokedAt);
        _ = builder.Property(r => r.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.SignerName).HasMaxLength(150);
        _ = builder.Property(r => r.SignerRole).HasMaxLength(150);
        _ = builder.Property(r => r.PurchaseOrderNumber).HasMaxLength(100);
        _ = builder.Property(r => r.SignatureType).HasMaxLength(20);
        _ = builder.Property(r => r.SignatureData);
        _ = builder.Property(r => r.SelectedOptionalItemIds);
        _ = builder.Property(r => r.ChangeRequest);
        _ = builder.Property(r => r.IpAddress).HasMaxLength(64);
        _ = builder.Property(r => r.UserAgent);
        _ = builder.Property(r => r.PayloadHash).HasMaxLength(64);
        _ = builder.Property(r => r.PdfHash).HasMaxLength(64);
        _ = builder.Property(r => r.SignedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Quote>().WithMany().HasForeignKey(r => r.QuoteId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => r.TokenHash).IsUnique();
        _ = builder.HasIndex(r => new { r.QuoteId, r.Status });
    }
}
