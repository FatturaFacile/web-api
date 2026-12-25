// <copyright file="ExportScheduleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps the analytics export schedules.</summary>
public sealed class ExportScheduleConfiguration : IEntityTypeConfiguration<ExportSchedule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExportSchedule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("analytics_export_schedules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.UserId);
        _ = builder.Property(s => s.DesignedReportId);
        _ = builder.Property(s => s.Name).HasMaxLength(150);
        _ = builder.Property(s => s.Frequency).HasMaxLength(10).IsRequired();
        _ = builder.Property(s => s.CronExpression).HasMaxLength(100);
        _ = builder.Property(s => s.Timezone).HasMaxLength(64).IsRequired();
        _ = builder.Property(s => s.Locale).HasMaxLength(10);
        _ = builder.Property(s => s.Format).HasMaxLength(10).IsRequired();
        _ = builder.Property(s => s.Delivery).HasMaxLength(10).IsRequired();
        _ = builder.Property(s => s.RecipientsJson).IsRequired();
        _ = builder.Property(s => s.RecipientUserIdsJson).IsRequired();
        _ = builder.Property(s => s.ExternalEmailsJson).IsRequired();
        _ = builder.Property(s => s.ChannelsJson).IsRequired();
        _ = builder.Property(s => s.LastStatus).HasMaxLength(10);
        _ = builder.Property(s => s.LastError).HasMaxLength(1000);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.TenantId, s.UserId });
        _ = builder.HasIndex(s => new { s.TenantId, s.IsActive, s.NextRunAt });
    }
}
