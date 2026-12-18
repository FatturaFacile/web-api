// <copyright file="HrScheduleGroupConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ScheduleGroup"/> to the hr_schedule_groups table.</summary>
public sealed class HrScheduleGroupConfiguration : IEntityTypeConfiguration<ScheduleGroup>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ScheduleGroup> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_schedule_groups");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Name }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
