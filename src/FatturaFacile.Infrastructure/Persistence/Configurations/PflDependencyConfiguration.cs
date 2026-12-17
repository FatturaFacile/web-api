// <copyright file="PflDependencyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PflDependency"/>.</summary>
public sealed class PflDependencyConfiguration : IEntityTypeConfiguration<PflDependency>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PflDependency> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pfl_task_dependencies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.PredecessorNodeId);
        _ = builder.Property(e => e.SuccessorNodeId);
        _ = builder.Property(e => e.DependencyType).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.LagDays);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId });
    }
}
