// <copyright file="HrTimePeriodClosingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TimePeriodClosing"/>.</summary>
public sealed class HrTimePeriodClosingConfiguration : IEntityTypeConfiguration<TimePeriodClosing>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TimePeriodClosing> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_time_period_closings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Month);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.ClosedByUserId);
        _ = builder.Property(e => e.ReopenedAt);
        _ = builder.Property(e => e.ReopenedByUserId);
        _ = builder.Property(e => e.ReopenReason);
        _ = builder.Property(e => e.ReopenCount);
        _ = builder.Property(e => e.Summary);
        _ = builder.Ignore(e => e.IsClosed);
        _ = builder.HasIndex(e => new { e.TenantId, e.Year, e.Month }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
