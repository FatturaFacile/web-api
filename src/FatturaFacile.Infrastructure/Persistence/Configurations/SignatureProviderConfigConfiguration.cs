// <copyright file="SignatureProviderConfigConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SignatureProviderConfig"/> to the signature_provider_configs table.</summary>
public sealed class SignatureProviderConfigConfiguration : IEntityTypeConfiguration<SignatureProviderConfig>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SignatureProviderConfig> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("signature_provider_configs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Provider).HasMaxLength(20);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(8);
        _ = builder.Property(e => e.Name).HasMaxLength(160);
        _ = builder.Property(e => e.CredentialsProtected);
        _ = builder.Property(e => e.CertificatePath).HasMaxLength(500);
        _ = builder.Property(e => e.IsSandbox);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.IsDefault);
        _ = builder.Property(e => e.SettingsJson);
        _ = builder.Property(e => e.LastTestedAt);
        _ = builder.Property(e => e.LastTestStatus).HasMaxLength(20);
        _ = builder.Property(e => e.LastTestMessage).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.IsDefault });
    }
}
