// <copyright file="WorkflowApprovalTokenConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WorkflowApprovalToken"/>.</summary>
public sealed class WorkflowApprovalTokenConfiguration : IEntityTypeConfiguration<WorkflowApprovalToken>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkflowApprovalToken> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("workflow_approval_tokens");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkflowInstanceStepId);
        _ = builder.Property(e => e.TokenHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.ActionType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.AuthorizedUserId);
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.Property(e => e.UsedAt);
        _ = builder.Property(e => e.RequiresReauth);
        _ = builder.Property(e => e.Amount).HasPrecision(19, 4);
        _ = builder.Property(e => e.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.FailedReauthCount);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => e.TokenHash).IsUnique();
        _ = builder.HasOne<WorkflowInstanceStep>().WithMany().HasForeignKey(e => e.WorkflowInstanceStepId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
