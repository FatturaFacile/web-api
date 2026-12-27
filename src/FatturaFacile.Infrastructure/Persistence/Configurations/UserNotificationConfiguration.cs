// <copyright file="UserNotificationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="UserNotification"/>.</summary>
public sealed class UserNotificationConfiguration : IEntityTypeConfiguration<UserNotification>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<UserNotification> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("user_notifications");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId).IsRequired();
        _ = builder.Property(e => e.Type).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Body).HasMaxLength(2000);
        _ = builder.Property(e => e.Url).HasMaxLength(500);
        _ = builder.Property(e => e.ReadAt);
        _ = builder.Property(e => e.ArchivedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.ReadAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.CreatedAt });
    }
}
