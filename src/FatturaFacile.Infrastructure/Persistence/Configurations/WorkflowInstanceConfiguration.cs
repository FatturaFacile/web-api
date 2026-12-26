// <copyright file="WorkflowInstanceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Mapping of the workflow instances.</summary>
public sealed class WorkflowInstanceConfiguration : IEntityTypeConfiguration<WorkflowInstance>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkflowInstance> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("workflow_instances");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WorkflowDefinitionId);
        _ = builder.Property(e => e.WorkflowDefinitionVersion);
        _ = builder.Property(e => e.ApprovableType).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.ApprovableId);
        _ = builder.Property(e => e.InitiatorUserId);
        _ = builder.Property(e => e.CurrentNodeId);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ContextSnapshotJson).IsRequired();
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.WithdrawnAt);
        _ = builder.Property(e => e.ClosingReason).HasMaxLength(2000);
        _ = builder.Property(e => e.BlockedReason).HasMaxLength(500);
        _ = builder.Property(e => e.BlockedAt);
        _ = builder.Property(e => e.AuditSequence);
        _ = builder.Property(e => e.LastAuditHash).HasMaxLength(64);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();

        // One running approval per document, whatever two requests do at the same time.
        _ = builder.HasIndex(e => new { e.TenantId, e.ApprovableType, e.ApprovableId })
            .IsUnique()
            .HasFilter("status = 'pending' AND deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.InitiatorUserId });
        _ = builder.HasIndex(e => e.WorkflowDefinitionId);
        _ = builder.HasOne<WorkflowDefinition>().WithMany().HasForeignKey(e => e.WorkflowDefinitionId).OnDelete(DeleteBehavior.Restrict);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
