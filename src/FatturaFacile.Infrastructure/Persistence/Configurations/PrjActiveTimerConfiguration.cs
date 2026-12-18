// <copyright file="PrjActiveTimerConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Mapping of the running project timers.</summary>
public sealed class PrjActiveTimerConfiguration : IEntityTypeConfiguration<PrjActiveTimer>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjActiveTimer> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_active_timers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.EmployeeUserId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.WbsNodeId);
        _ = builder.Property(e => e.ActivityTypeCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.IsBillable);
        _ = builder.Property(e => e.Description).HasMaxLength(2000);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.AccumulatedSeconds);
        _ = builder.Property(e => e.IsPaused);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeUserId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId });
    }
}
