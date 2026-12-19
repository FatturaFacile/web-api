// <copyright file="SignatureRecipientConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SignatureRecipient"/> to the signature_recipients table.</summary>
public sealed class SignatureRecipientConfiguration : IEntityTypeConfiguration<SignatureRecipient>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SignatureRecipient> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("signature_recipients");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EnvelopeId);
        _ = builder.Property(e => e.SigningOrder);
        _ = builder.Property(e => e.Role).HasMaxLength(20);
        _ = builder.Property(e => e.FullName).HasMaxLength(160);
        _ = builder.Property(e => e.Email).HasMaxLength(190);
        _ = builder.Property(e => e.Phone).HasMaxLength(20);
        _ = builder.Property(e => e.IdentityMetadataProtected);
        _ = builder.Property(e => e.AuthMethod).HasMaxLength(30);
        _ = builder.Property(e => e.SignatureBoxJson).HasMaxLength(500);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.AccessTokenProtected);
        _ = builder.Property(e => e.AccessTokenHash).HasMaxLength(64);
        _ = builder.Property(e => e.TokenExpiresAt);
        _ = builder.Property(e => e.OtpHash);
        _ = builder.Property(e => e.OtpExpiresAt);
        _ = builder.Property(e => e.OtpAttempts);
        _ = builder.Property(e => e.NotifiedAt);
        _ = builder.Property(e => e.ViewedAt);
        _ = builder.Property(e => e.ConsentAt);
        _ = builder.Property(e => e.SignedAt);
        _ = builder.Property(e => e.DeclinedAt);
        _ = builder.Property(e => e.DeclineReason).HasMaxLength(1000);
        _ = builder.Property(e => e.SignatureMethod).HasMaxLength(60);
        _ = builder.Property(e => e.SignatureData);
        _ = builder.Property(e => e.CertificateSerial).HasMaxLength(190);
        _ = builder.Property(e => e.CertificateSubject).HasMaxLength(255);
        _ = builder.Property(e => e.ExternalId).HasMaxLength(190);
        _ = builder.Property(e => e.BiometricPayload);
        _ = builder.Property(e => e.BiometricDocumentSha256).HasMaxLength(64);
        _ = builder.Property(e => e.BiometricCapturedAt);
        _ = builder.HasIndex(e => e.AccessTokenHash);
        _ = builder.HasIndex(e => new { e.EnvelopeId, e.SigningOrder });
    }
}
