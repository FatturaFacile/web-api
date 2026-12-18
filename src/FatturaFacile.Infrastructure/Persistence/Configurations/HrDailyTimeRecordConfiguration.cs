// <copyright file="HrDailyTimeRecordConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DailyTimeRecord"/>.</summary>
public sealed class HrDailyTimeRecordConfiguration : IEntityTypeConfiguration<DailyTimeRecord>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DailyTimeRecord> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_time_daily_records");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.WorkDate);
        _ = builder.Property(e => e.WorkedMinutes);
        _ = builder.Property(e => e.StartTime);
        _ = builder.Property(e => e.EndTime);
        _ = builder.Property(e => e.Note);
        _ = builder.Property(e => e.BreakMinutes);
        _ = builder.Property(e => e.QualifyingBreakMinutes);
        _ = builder.Property(e => e.WorkLocation).HasMaxLength(16);
        _ = builder.Property(e => e.WorkLocationNote).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.WorkDate }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkDate });
    }
}
