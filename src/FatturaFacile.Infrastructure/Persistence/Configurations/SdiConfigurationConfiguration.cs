// <copyright file="SdiConfigurationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SdiConfiguration"/> to the Laravel table "sdi_configurations".
/// </summary>
public sealed class SdiConfigurationConfiguration : IEntityTypeConfiguration<SdiConfiguration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SdiConfiguration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sdi_configurations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TransmitterCountryCode).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.TransmitterFiscalCode).HasMaxLength(28);
        _ = builder.Property(e => e.ProgressivoInvioCounter);
        _ = builder.Property(e => e.ChannelType).HasMaxLength(30);
        _ = builder.Property(e => e.DefaultCodiceDestinatario).HasMaxLength(7).IsRequired();
        _ = builder.Property(e => e.PecAddress).HasMaxLength(255);
        _ = builder.Property(e => e.SignatureMode).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.CertificateReference).HasMaxLength(255);
        _ = builder.Property(e => e.AutoSignOnSend);
        _ = builder.Property(e => e.LegalArchivingEnabled);
        _ = builder.Property(e => e.SandboxSimulatorEnabled);
        _ = builder.Property(e => e.EncryptedCredentials);
        _ = builder.Property(e => e.EncryptedCertificate);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId).IsUnique();
    }
}
