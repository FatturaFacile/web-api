// <copyright file="HrScheduleGroupMemberConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ScheduleGroupMember"/> to the hr_schedule_group_members table.</summary>
public sealed class HrScheduleGroupMemberConfiguration : IEntityTypeConfiguration<ScheduleGroupMember>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ScheduleGroupMember> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_schedule_group_members");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ScheduleGroupId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.ValidFrom });
        _ = builder.HasIndex(e => e.ScheduleGroupId);
    }
}
