// <copyright file="ScheduledReportDeliveryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Reports;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ScheduledReportDelivery"/> to the Laravel table "scheduled_report_deliveries".
/// </summary>
public sealed class ScheduledReportDeliveryConfiguration : IEntityTypeConfiguration<ScheduledReportDelivery>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ScheduledReportDelivery> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("scheduled_report_deliveries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.UserId).IsRequired();
        _ = builder.Property(d => d.NotificationPreferenceId);
        _ = builder.Property(d => d.RecipientEmail).HasMaxLength(190).IsRequired();
        _ = builder.Property(d => d.Frequency).HasMaxLength(20).IsRequired();
        _ = builder.Property(d => d.PeriodKey).HasMaxLength(40).IsRequired();
        _ = builder.Property(d => d.Language).HasMaxLength(10).IsRequired();
        _ = builder.Property(d => d.IsTest);
        _ = builder.Property(d => d.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(d => d.MessageId).HasMaxLength(190);
        _ = builder.Property(d => d.ProviderStatus).HasMaxLength(60);
        _ = builder.Property(d => d.ErrorMessage).HasMaxLength(1000);
        _ = builder.Property(d => d.QueuedAt);
        _ = builder.Property(d => d.SentAt);
        _ = builder.Property(d => d.OpenedAt);
        _ = builder.Property(d => d.ClickedAt);
        _ = builder.Property(d => d.OpenCount);
        _ = builder.Property(d => d.ClickCount);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<NotificationPreference>().WithMany().HasForeignKey(d => d.NotificationPreferenceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(d => new { d.TenantId, d.UserId, d.CreatedAt });
        _ = builder.HasIndex(d => new { d.TenantId, d.IsTest, d.UserId, d.QueuedAt });
    }
}
