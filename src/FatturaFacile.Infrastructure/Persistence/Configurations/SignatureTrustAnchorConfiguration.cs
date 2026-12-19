// <copyright file="SignatureTrustAnchorConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SignatureTrustAnchor"/> to the signature_trust_anchors table.</summary>
public sealed class SignatureTrustAnchorConfiguration : IEntityTypeConfiguration<SignatureTrustAnchor>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SignatureTrustAnchor> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("signature_trust_anchors");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Source).HasMaxLength(SignatureTrustSources.MaxLength).IsRequired();
        _ = builder.Property(e => e.Thumbprint).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Subject).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.ServiceType).HasMaxLength(200);
        _ = builder.Property(e => e.ProviderName).HasMaxLength(300);
        _ = builder.Property(e => e.CertificateBase64).IsRequired();
        _ = builder.Property(e => e.NotBefore);
        _ = builder.Property(e => e.NotAfter);
        _ = builder.Property(e => e.SyncedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Source, e.Thumbprint });
    }
}
