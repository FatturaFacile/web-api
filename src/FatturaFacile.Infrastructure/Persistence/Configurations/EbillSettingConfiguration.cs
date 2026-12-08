// <copyright file="EbillSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SwissEbill;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EbillSetting"/> to the Laravel table "ebill_settings".
/// </summary>
public sealed class EbillSettingConfiguration : IEntityTypeConfiguration<EbillSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EbillSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ebill_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.IssuerName).HasMaxLength(120);
        _ = builder.Property(e => e.IsDefault);
        _ = builder.Property(e => e.EbillEnabled);
        _ = builder.Property(e => e.BillerId).HasMaxLength(17);
        _ = builder.Property(e => e.Provider).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ChannelProtocol).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ApiBaseUrl).HasMaxLength(255);
        _ = builder.Property(e => e.ClientId).HasMaxLength(190);
        _ = builder.Property(e => e.ClientSecret);
        _ = builder.Property(e => e.SigningCertificatePem);
        _ = builder.Property(e => e.PrivateKeyPem);
        _ = builder.Property(e => e.WebhookSecret);
        _ = builder.Property(e => e.WebhookSlug).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.WebhookAuthMode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.WebhookMtlsFingerprint).HasMaxLength(128);
        _ = builder.Property(e => e.AutoSendOnInvoiceIssue);
        _ = builder.Property(e => e.AttachCourtesyPdf);
        _ = builder.Property(e => e.DefaultEbinterfaceVersion).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.LastConnectionTestedAt);
        _ = builder.Property(e => e.ConnectionStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LastConnectionLatencyMs);
        _ = builder.Property(e => e.LastConnectionMessage).HasMaxLength(255);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.WebhookSlug).IsUnique();
        _ = builder.HasIndex(e => e.TenantId);
    }
}
