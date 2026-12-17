// <copyright file="PrjTaskDependencyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjTaskDependency"/>.</summary>
public sealed class PrjTaskDependencyConfiguration : IEntityTypeConfiguration<PrjTaskDependency>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjTaskDependency> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_task_dependencies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.PredecessorTaskId);
        _ = builder.Property(e => e.SuccessorTaskId);
        _ = builder.Property(e => e.DependencyType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LagDays);
        _ = builder.HasIndex(e => new { e.TenantId, e.PredecessorTaskId, e.SuccessorTaskId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
