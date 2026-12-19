// <copyright file="SignatureEnvelopeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SignatureEnvelope"/> to the signature_envelopes table.</summary>
public sealed class SignatureEnvelopeConfiguration : IEntityTypeConfiguration<SignatureEnvelope>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SignatureEnvelope> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("signature_envelopes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.SignableType).HasMaxLength(40);
        _ = builder.Property(e => e.SignableId);
        _ = builder.Property(e => e.VerificationCode).HasMaxLength(30);
        _ = builder.Property(e => e.Title).HasMaxLength(200);
        _ = builder.Property(e => e.Subject).HasMaxLength(200);
        _ = builder.Property(e => e.Message).HasMaxLength(2000);
        _ = builder.Property(e => e.RequiredLevel).HasMaxLength(8);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(8);
        _ = builder.Property(e => e.RoutingMode).HasMaxLength(12);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.ProviderConfigId);
        _ = builder.Property(e => e.Provider).HasMaxLength(20);
        _ = builder.Property(e => e.Locale).HasMaxLength(10);
        _ = builder.Property(e => e.DocumentFormat).HasMaxLength(10);
        _ = builder.Property(e => e.FileName).HasMaxLength(255);
        _ = builder.Property(e => e.OriginalPath).HasMaxLength(500);
        _ = builder.Property(e => e.WorkingPath).HasMaxLength(500);
        _ = builder.Property(e => e.SignedPath).HasMaxLength(500);
        _ = builder.Property(e => e.OriginalSha256).HasMaxLength(64);
        _ = builder.Property(e => e.SignedSha256).HasMaxLength(64);
        _ = builder.Property(e => e.ExternalId).HasMaxLength(190);
        _ = builder.Property(e => e.SentAt);
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.LastReminderAt);
        _ = builder.Property(e => e.RemindersSentJson);
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.HasIndex(e => e.VerificationCode);
        _ = builder.HasIndex(e => e.OriginalSha256);
        _ = builder.HasIndex(e => e.SignedSha256);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.SignableType, e.SignableId });
    }
}
