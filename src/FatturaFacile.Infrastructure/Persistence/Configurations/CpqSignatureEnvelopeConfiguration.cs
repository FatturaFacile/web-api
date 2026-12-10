// <copyright file="CpqSignatureEnvelopeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Quoting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CpqSignatureEnvelope"/> to "cpq_signature_envelopes". The envelopes go with their quote revision.
/// </summary>
public sealed class CpqSignatureEnvelopeConfiguration : IEntityTypeConfiguration<CpqSignatureEnvelope>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CpqSignatureEnvelope> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cpq_signature_envelopes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.QuoteId);
        _ = builder.Property(e => e.Level).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.Provider).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.SignerName).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.SignerRole).HasMaxLength(120);
        _ = builder.Property(e => e.SignerEmail).HasMaxLength(190);
        _ = builder.Property(e => e.SignerPhone).HasMaxLength(40);
        _ = builder.Property(e => e.OtpChannel).HasMaxLength(8);
        _ = builder.Property(e => e.OtpHash).HasMaxLength(255);
        _ = builder.Property(e => e.OtpExpiresAt);
        _ = builder.Property(e => e.OtpAttempts);
        _ = builder.Property(e => e.ProviderReference).HasMaxLength(190);
        _ = builder.Property(e => e.DocumentHash).HasMaxLength(64);
        _ = builder.Property(e => e.ConsentGiven);
        _ = builder.Property(e => e.SignerIp).HasMaxLength(45);
        _ = builder.Property(e => e.SignerUserAgent).HasMaxLength(500);
        _ = builder.Property(e => e.SignedAt);
        _ = builder.Property(e => e.VerificationMetadata);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CpqQuote>().WithMany().HasForeignKey(e => e.QuoteId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.QuoteId, e.Status });
        _ = builder.HasIndex(e => e.ProviderReference);
    }
}
