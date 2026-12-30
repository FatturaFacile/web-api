// <copyright file="WorkflowApprovalMatrixConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WorkflowApprovalMatrix"/>.</summary>
public sealed class WorkflowApprovalMatrixConfiguration : IEntityTypeConfiguration<WorkflowApprovalMatrix>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkflowApprovalMatrix> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("workflow_approval_matrices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.SubjectType).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.Priority);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.IsDefault);
        _ = builder.Property(e => e.AutoApproveBelow).HasPrecision(19, 4);
        _ = builder.Property(e => e.FallbackApproverType).HasMaxLength(30);
        _ = builder.Property(e => e.FallbackApproverValue).HasMaxLength(255);
        _ = builder.Property(e => e.ConditionsJson).IsRequired();
        _ = builder.Property(e => e.TiersJson).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.SubjectType, e.IsActive });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
