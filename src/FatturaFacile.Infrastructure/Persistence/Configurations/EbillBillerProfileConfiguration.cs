// <copyright file="EbillBillerProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="EbillBillerProfile"/> to the ebill_biller_profiles table.</summary>
public sealed class EbillBillerProfileConfiguration : IEntityTypeConfiguration<EbillBillerProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EbillBillerProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ebill_biller_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.BillerId).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.BillerName).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.UidChe).HasMaxLength(20);
        _ = builder.Property(e => e.VatNumberChe).HasMaxLength(20);
        _ = builder.Property(e => e.NetworkPartner).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Provider).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ApiBaseUrl).HasMaxLength(255);
        _ = builder.Property(e => e.ClientId).HasMaxLength(190);
        _ = builder.Property(e => e.ClientSecret);
        _ = builder.Property(e => e.SigningCertificatePem);
        _ = builder.Property(e => e.PrivateKeyPem);
        _ = builder.Property(e => e.CertificateExpiresAt);
        _ = builder.Property(e => e.DefaultIban).HasMaxLength(40);
        _ = builder.Property(e => e.DefaultQrIban).HasMaxLength(40);
        _ = builder.Property(e => e.StandingApprovalEnabled);
        _ = builder.Property(e => e.FallbackChannel).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.FallbackDelayHours);
        _ = builder.Property(e => e.AttachCourtesyPdf);
        _ = builder.Property(e => e.WebhookSlug).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.WebhookSecret);
        _ = builder.Property(e => e.Active);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => e.WebhookSlug).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Active });
    }
}
