// <copyright file="PortalSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PortalSetting"/> to "portal_settings": one live row per tenant, with the portal slug and the custom
/// domain unique across tenants.
/// </summary>
public sealed class PortalSettingConfiguration : IEntityTypeConfiguration<PortalSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PortalSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("portal_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.PortalSlug).HasMaxLength(PortalSetting.SlugMaxLength);
        _ = builder.Property(s => s.CustomDomain).HasMaxLength(PortalSetting.DomainMaxLength);
        _ = builder.Property(s => s.LogoUrl).HasMaxLength(PortalSetting.UrlMaxLength);
        _ = builder.Property(s => s.FaviconUrl).HasMaxLength(PortalSetting.UrlMaxLength);
        _ = builder.Property(s => s.PrimaryColor).HasMaxLength(PortalSetting.ColorLength);
        _ = builder.Property(s => s.SecondaryColor).HasMaxLength(PortalSetting.ColorLength);
        _ = builder.Property(s => s.SupportEmail).HasMaxLength(PortalSetting.EmailMaxLength);
        _ = builder.Property(s => s.PrivacyPolicyUrl).HasMaxLength(PortalSetting.UrlMaxLength);
        _ = builder.Property(s => s.RequireOtp);
        _ = builder.Property(s => s.AllowPartialPayments);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => s.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(s => s.PortalSlug).IsUnique().HasFilter("deleted_at IS NULL AND portal_slug IS NOT NULL");
        _ = builder.HasIndex(s => s.CustomDomain).IsUnique().HasFilter("deleted_at IS NULL AND custom_domain IS NOT NULL");
    }
}
