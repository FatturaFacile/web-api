// <copyright file="NotificationEmailTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="NotificationEmailTemplate"/>.</summary>
public sealed class NotificationEmailTemplateConfiguration : IEntityTypeConfiguration<NotificationEmailTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<NotificationEmailTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("notification_email_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.EventKey).HasMaxLength(100);
        _ = builder.Property(e => e.Locale).HasMaxLength(10);
        _ = builder.Property(e => e.Subject).HasMaxLength(255);
        _ = builder.Property(e => e.BodyHtml).HasMaxLength(100000);
        _ = builder.Property(e => e.BodyText).HasMaxLength(100000);
        _ = builder.HasIndex(e => new { e.TenantId, e.EventKey, e.Locale }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
