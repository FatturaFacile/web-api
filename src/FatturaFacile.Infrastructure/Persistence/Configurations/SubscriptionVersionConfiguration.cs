// <copyright file="SubscriptionVersionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SubscriptionVersion"/> to the Laravel table "sub_subscription_versions".
/// </summary>
public sealed class SubscriptionVersionConfiguration : IEntityTypeConfiguration<SubscriptionVersion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SubscriptionVersion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_subscription_versions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(v => v.TenantId);
        _ = builder.Property(v => v.SubscriptionId).IsRequired();
        _ = builder.Property(v => v.VersionNumber);
        _ = builder.Property(v => v.EffectiveDate);
        _ = builder.Property(v => v.ChangeType).HasMaxLength(30).IsRequired();
        _ = builder.Property(v => v.MrrBefore).HasPrecision(18, 2);
        _ = builder.Property(v => v.MrrAfter).HasPrecision(18, 2);
        _ = builder.Property(v => v.MrrDelta).HasPrecision(18, 2);
        _ = builder.Property(v => v.ProrationAmount).HasPrecision(18, 2);
        _ = builder.Property(v => v.SnapshotPayload).IsRequired();
        _ = builder.Property(v => v.ChangeReason).HasMaxLength(SubscriptionVersion.ReasonMaxLength);
        _ = builder.Property(v => v.ActorUserId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(v => v.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Subscription>().WithMany().HasForeignKey(v => v.SubscriptionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(v => new { v.SubscriptionId, v.VersionNumber });
    }
}
