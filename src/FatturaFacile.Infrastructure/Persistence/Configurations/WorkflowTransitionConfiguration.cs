// <copyright file="WorkflowTransitionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WorkflowTransition"/>.</summary>
public sealed class WorkflowTransitionConfiguration : IEntityTypeConfiguration<WorkflowTransition>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkflowTransition> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("workflow_transitions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkflowDefinitionId);
        _ = builder.Property(e => e.FromNodeId);
        _ = builder.Property(e => e.ToNodeId);
        _ = builder.Property(e => e.ActionTrigger).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Priority);
        _ = builder.Property(e => e.ConditionRulesJson).IsRequired();
        _ = builder.Property(e => e.ConditionExpression).HasMaxLength(500);
        _ = builder.Property(e => e.Label).HasMaxLength(100);
        _ = builder.HasIndex(e => new { e.WorkflowDefinitionId, e.FromNodeId, e.Priority });
        _ = builder.HasOne<WorkflowDefinition>().WithMany().HasForeignKey(e => e.WorkflowDefinitionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WorkflowNode>().WithMany().HasForeignKey(e => e.FromNodeId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WorkflowNode>().WithMany().HasForeignKey(e => e.ToNodeId).OnDelete(DeleteBehavior.Cascade);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
