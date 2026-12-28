// <copyright file="NotificationBrandingSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="NotificationBrandingSetting"/>.</summary>
public sealed class NotificationBrandingSettingConfiguration : IEntityTypeConfiguration<NotificationBrandingSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<NotificationBrandingSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("notification_branding_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LogoUrl).HasMaxLength(500);
        _ = builder.Property(e => e.PrimaryColor).HasMaxLength(20);
        _ = builder.Property(e => e.SecondaryColor).HasMaxLength(20);
        _ = builder.Property(e => e.FooterText).HasMaxLength(1000);
        _ = builder.Property(e => e.SenderName).HasMaxLength(120);
        _ = builder.Property(e => e.SenderEmail).HasMaxLength(160);
        _ = builder.HasIndex(e => e.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
