// <copyright file="RevenueScheduleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RevenueSchedule"/> to the Laravel table "sub_revenue_schedules".
/// </summary>
public sealed class RevenueScheduleConfiguration : IEntityTypeConfiguration<RevenueSchedule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RevenueSchedule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_revenue_schedules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PerformanceObligationId).IsRequired();
        _ = builder.Property(e => e.PeriodDate);
        _ = builder.Property(e => e.ScheduledAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.RecognizedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.IsRecognized);
        _ = builder.Property(e => e.RecognizedAt);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PerformanceObligation>().WithMany().HasForeignKey(e => e.PerformanceObligationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.IsRecognized, e.PeriodDate });
        _ = builder.HasIndex(e => e.PerformanceObligationId);
    }
}
