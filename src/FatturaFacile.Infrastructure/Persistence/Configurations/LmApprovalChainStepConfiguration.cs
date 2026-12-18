// <copyright file="LmApprovalChainStepConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LmApprovalChainStep"/> to the lm_leave_approval_chain_steps table.</summary>
public sealed class LmApprovalChainStepConfiguration : IEntityTypeConfiguration<LmApprovalChainStep>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LmApprovalChainStep> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lm_leave_approval_chain_steps");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ChainId);
        _ = builder.Property(e => e.StepOrder);
        _ = builder.Property(e => e.Label).HasMaxLength(120);
        _ = builder.Property(e => e.ApproverKind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ApproverRole).HasMaxLength(40);
        _ = builder.Property(e => e.ApproverUserId);
        _ = builder.HasIndex(e => new { e.TenantId, e.ChainId });
    }
}
