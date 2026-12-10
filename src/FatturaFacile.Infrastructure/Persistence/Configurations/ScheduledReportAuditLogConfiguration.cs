// <copyright file="ScheduledReportAuditLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ScheduledReportAuditLog"/> to the Laravel table "scheduled_report_audit_logs".
/// </summary>
public sealed class ScheduledReportAuditLogConfiguration : IEntityTypeConfiguration<ScheduledReportAuditLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ScheduledReportAuditLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("scheduled_report_audit_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.EventType).HasMaxLength(40).IsRequired();
        _ = builder.Property(l => l.OccurredAt);
        _ = builder.Property(l => l.UserId);
        _ = builder.Property(l => l.DeliveryId);
        _ = builder.Property(l => l.RecipientEmail).HasMaxLength(190);
        _ = builder.Property(l => l.PeriodKey).HasMaxLength(40);
        _ = builder.Property(l => l.MessageId).HasMaxLength(190);
        _ = builder.Property(l => l.ProviderStatus).HasMaxLength(60);
        _ = builder.Property(l => l.IpAddress).HasMaxLength(45);
        _ = builder.Property(l => l.UserAgent).HasMaxLength(ScheduledReportAuditLog.UserAgentMaxLength);
        _ = builder.Property(l => l.Metadata)
            .HasConversion(JsonColumnConversions.JsonMapConverter, JsonColumnConversions.JsonMapComparer);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.TenantId, l.OccurredAt });
        _ = builder.HasIndex(l => l.DeliveryId);
    }
}
