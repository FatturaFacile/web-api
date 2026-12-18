// <copyright file="AttMonthClosureConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AttMonthClosure"/>.</summary>
public sealed class AttMonthClosureConfiguration : IEntityTypeConfiguration<AttMonthClosure>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AttMonthClosure> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("att_month_closures");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Month);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Totals);
        _ = builder.Property(e => e.PayrollPayload);
        _ = builder.Property(e => e.ClosedByUserId);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.Year, e.Month }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
