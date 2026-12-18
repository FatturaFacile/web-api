// <copyright file="HrTimeBadgeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TimeBadge"/>.</summary>
public sealed class HrTimeBadgeConfiguration : IEntityTypeConfiguration<TimeBadge>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TimeBadge> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_time_badges");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.BadgeCode).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.BadgeCode }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId });
    }
}
