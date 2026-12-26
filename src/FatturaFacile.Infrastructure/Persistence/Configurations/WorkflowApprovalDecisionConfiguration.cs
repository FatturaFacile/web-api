// <copyright file="WorkflowApprovalDecisionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Mapping of the decisions.</summary>
public sealed class WorkflowApprovalDecisionConfiguration : IEntityTypeConfiguration<WorkflowApprovalDecision>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkflowApprovalDecision> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("approval_decisions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkflowInstanceId);
        _ = builder.Property(e => e.WorkflowInstanceStepId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.EffectiveUserId);
        _ = builder.Property(e => e.Decision).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Comment).HasMaxLength(2000);
        _ = builder.Property(e => e.IpAddress).HasMaxLength(64);
        _ = builder.Property(e => e.UserAgent).HasMaxLength(512);
        _ = builder.Property(e => e.Channel).HasMaxLength(20);
        _ = builder.Property(e => e.SignaturePayloadJson);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.HasIndex(e => e.WorkflowInstanceId);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.DecidedAt });

        // A step is decided once; it may be handed over any number of times before that.
        _ = builder.HasIndex(e => e.WorkflowInstanceStepId).IsUnique().HasFilter("decision <> 'reassign' AND deleted_at IS NULL");
        _ = builder.HasOne<WorkflowInstanceStep>().WithMany().HasForeignKey(e => e.WorkflowInstanceStepId).OnDelete(DeleteBehavior.Cascade);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
