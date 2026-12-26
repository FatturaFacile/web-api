// <copyright file="WorkflowNodeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WorkflowNode"/>.</summary>
public sealed class WorkflowNodeConfiguration : IEntityTypeConfiguration<WorkflowNode>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkflowNode> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("workflow_nodes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkflowDefinitionId);
        _ = builder.Property(e => e.NodeKey).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.NodeType).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.ApprovalType).HasMaxLength(50);
        _ = builder.Property(e => e.AssigneeType).HasMaxLength(50);
        _ = builder.Property(e => e.AssigneeId).HasMaxLength(255);
        _ = builder.Property(e => e.TimeoutHours);
        _ = builder.Property(e => e.EscalationRuleId);
        _ = builder.Property(e => e.BusinessCalendarId);
        _ = builder.Property(e => e.UiMetadataJson).IsRequired();
        _ = builder.Property(e => e.ConfigJson).IsRequired();
        _ = builder.HasIndex(e => new { e.WorkflowDefinitionId, e.NodeKey }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<WorkflowDefinition>().WithMany().HasForeignKey(e => e.WorkflowDefinitionId).OnDelete(DeleteBehavior.Cascade);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
