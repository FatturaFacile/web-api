// <copyright file="NotificationDeviceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="NotificationDevice"/>.</summary>
public sealed class NotificationDeviceConfiguration : IEntityTypeConfiguration<NotificationDevice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<NotificationDevice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("notification_devices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.LastSeenAt);
        _ = builder.Property(e => e.Platform).HasMaxLength(10);
        _ = builder.Property(e => e.Token).HasMaxLength(500);
        _ = builder.Property(e => e.Name).HasMaxLength(120);
        _ = builder.HasIndex(e => e.Token).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => e.UserId);
    }
}
