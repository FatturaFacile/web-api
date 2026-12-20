// <copyright file="DocumentSigningSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DocumentSigningSetting"/> to the document_signing_settings table.</summary>
public sealed class DocumentSigningSettingConfiguration : IEntityTypeConfiguration<DocumentSigningSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DocumentSigningSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("document_signing_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Driver).HasMaxLength(20);
        _ = builder.Property(e => e.Certificate);
        _ = builder.Property(e => e.PrivateKey);
        _ = builder.Property(e => e.Passphrase);
        _ = builder.Property(e => e.CertificateExpiresAt);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
