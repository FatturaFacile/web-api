// <copyright file="PrjTaskAssignmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjTaskAssignment"/>.</summary>
public sealed class PrjTaskAssignmentConfiguration : IEntityTypeConfiguration<PrjTaskAssignment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjTaskAssignment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_task_assignments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.TaskId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.RoleDescription).HasMaxLength(100);
        _ = builder.Property(e => e.AllocatedHours).HasPrecision(12, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.TaskId, e.UserId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
