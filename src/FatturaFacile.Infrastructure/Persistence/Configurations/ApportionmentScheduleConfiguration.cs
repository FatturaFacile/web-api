// <copyright file="ApportionmentScheduleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ApportionmentSchedule"/> to the Laravel table "apportionment_schedules".</summary>
public sealed class ApportionmentScheduleConfiguration : IEntityTypeConfiguration<ApportionmentSchedule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ApportionmentSchedule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("apportionment_schedules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Description);
        _ = builder.HasIndex(e => new { e.TenantId, e.Name }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
