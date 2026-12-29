// <copyright file="CertifiedReceiptConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.CertifiedMail;

/// <summary>
/// Maps <see cref="CertifiedReceipt"/> to the certified_receipts table.
/// </summary>
public sealed class CertifiedReceiptConfiguration : IEntityTypeConfiguration<CertifiedReceipt>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CertifiedReceipt> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("certified_receipts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.ReceiptType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ProviderType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Identifier).HasMaxLength(500);
        _ = builder.Property(e => e.ReceiptMessageId).HasMaxLength(500);
        _ = builder.Property(e => e.ErrorCode).HasMaxLength(40);
        _ = builder.Property(e => e.DeliveryMode).HasMaxLength(20);
        _ = builder.Property(e => e.Issuer).HasMaxLength(190);
        _ = builder.Property(e => e.RawPath).HasMaxLength(255);
        _ = builder.Property(e => e.RawSha256).HasMaxLength(64);
        _ = builder.Property(e => e.SignatureStatus).HasMaxLength(20).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CertifiedMessage>().WithMany().HasForeignKey(e => e.MessageId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.MessageId });
    }
}
