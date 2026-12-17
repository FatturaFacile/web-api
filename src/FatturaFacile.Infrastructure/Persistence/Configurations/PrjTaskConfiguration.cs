// <copyright file="PrjTaskConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjTask"/>.</summary>
public sealed class PrjTaskConfiguration : IEntityTypeConfiguration<PrjTask>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjTask> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_tasks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.PhaseId);
        _ = builder.Property(e => e.MilestoneId);
        _ = builder.Property(e => e.ParentTaskId);
        _ = builder.Property(e => e.TaskNumber).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.WbsCode).HasMaxLength(50);
        _ = builder.Property(e => e.SortOrder);
        _ = builder.Property(e => e.Title).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Priority).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PlannedStartDate);
        _ = builder.Property(e => e.PlannedEndDate);
        _ = builder.Property(e => e.BaselineStartDate);
        _ = builder.Property(e => e.BaselineEndDate);
        _ = builder.Property(e => e.ActualStartDate);
        _ = builder.Property(e => e.ActualEndDate);
        _ = builder.Property(e => e.EstimatedHours).HasPrecision(12, 2);
        _ = builder.Property(e => e.ActualHours).HasPrecision(12, 2);
        _ = builder.Property(e => e.ProgressPercentage).HasPrecision(5, 2);
        _ = builder.Property(e => e.IsMilestoneDriver);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.SortOrder });
        _ = builder.HasIndex(e => new { e.TenantId, e.ParentTaskId });
    }
}
