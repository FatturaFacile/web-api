// <copyright file="WorkflowInstanceStepConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Mapping of the approval steps.</summary>
public sealed class WorkflowInstanceStepConfiguration : IEntityTypeConfiguration<WorkflowInstanceStep>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkflowInstanceStep> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("workflow_instance_steps");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkflowInstanceId);
        _ = builder.Property(e => e.WorkflowNodeId);
        _ = builder.Property(e => e.AssignedUserId);
        _ = builder.Property(e => e.AssignedRole).HasMaxLength(100);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.TierLevel);
        _ = builder.Property(e => e.Activation);
        _ = builder.Property(e => e.DueAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.EscalatedAt);
        _ = builder.Property(e => e.EscalationLevel);
        _ = builder.Property(e => e.RemindedAt);
        _ = builder.Property(e => e.PendingTiersJson);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => e.WorkflowInstanceId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.AssignedUserId });
        _ = builder.HasOne<WorkflowInstance>().WithMany().HasForeignKey(e => e.WorkflowInstanceId).OnDelete(DeleteBehavior.Cascade);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
