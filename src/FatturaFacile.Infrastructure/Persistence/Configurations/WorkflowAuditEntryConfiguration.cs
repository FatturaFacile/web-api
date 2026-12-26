// <copyright file="WorkflowAuditEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Mapping of the audit chain of the instances.</summary>
public sealed class WorkflowAuditEntryConfiguration : IEntityTypeConfiguration<WorkflowAuditEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkflowAuditEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("workflow_audit_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkflowInstanceId);
        _ = builder.Property(e => e.WorkflowInstanceStepId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.EventType).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.EventPayloadJson).IsRequired();
        _ = builder.Property(e => e.ActorUserId);
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.Property(e => e.PreviousHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.HmacSignature).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.KeyVersion);
        _ = builder.HasIndex(e => new { e.WorkflowInstanceId, e.Sequence }).IsUnique();
        _ = builder.HasOne<WorkflowInstance>().WithMany().HasForeignKey(e => e.WorkflowInstanceId).OnDelete(DeleteBehavior.Cascade);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
