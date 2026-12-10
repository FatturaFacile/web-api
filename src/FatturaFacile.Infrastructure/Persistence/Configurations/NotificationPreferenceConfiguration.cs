// <copyright file="NotificationPreferenceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="NotificationPreference"/> to the Laravel table "notification_preferences": one row per user in a company.
/// </summary>
public sealed class NotificationPreferenceConfiguration : IEntityTypeConfiguration<NotificationPreference>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<NotificationPreference> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("notification_preferences");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.UserId).IsRequired();
        _ = builder.Property(p => p.Enabled);
        _ = builder.Property(p => p.Frequency).HasMaxLength(20).IsRequired();
        _ = builder.Property(p => p.CustomCron).HasMaxLength(NotificationPreference.CustomCronMaxLength);
        _ = builder.Property(p => p.SendTime).HasMaxLength(5).IsRequired();
        _ = builder.Property(p => p.DayOfWeek);
        _ = builder.Property(p => p.DayOfMonth);
        _ = builder.Property(p => p.Language).HasMaxLength(10).IsRequired();
        _ = builder.Property(p => p.IncludeDashboard);
        _ = builder.Property(p => p.IncludeBilling);
        _ = builder.Property(p => p.IncludeDeadlines);
        _ = builder.Property(p => p.IncludeCrm);
        _ = builder.Property(p => p.IncludeCalendar);
        _ = builder.Property(p => p.IncludeInventory);
        _ = builder.Property(p => p.IncludeSupport);
        _ = builder.Property(p => p.IncludeNews);
        _ = builder.Property(p => p.IncludeInsights);
        _ = builder.Property(p => p.LastSentAt);
        _ = builder.Property(p => p.LastPeriodKey).HasMaxLength(40);
        _ = builder.Property(p => p.UnsubscribedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => new { p.TenantId, p.UserId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
