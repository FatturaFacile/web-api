// <copyright file="LmRequestApprovalStepConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LmRequestApprovalStep"/> to the lm_leave_request_approval_steps table.</summary>
public sealed class LmRequestApprovalStepConfiguration : IEntityTypeConfiguration<LmRequestApprovalStep>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LmRequestApprovalStep> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lm_leave_request_approval_steps");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LeaveRequestId);
        _ = builder.Property(e => e.StepOrder);
        _ = builder.Property(e => e.Label).HasMaxLength(120);
        _ = builder.Property(e => e.ApproverKind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ApproverRole).HasMaxLength(40);
        _ = builder.Property(e => e.ApproverUserId);
        _ = builder.Property(e => e.Decision).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DecidedByUserId);
        _ = builder.Property(e => e.OnBehalfOfUserId);
        _ = builder.Property(e => e.Comment).HasMaxLength(1000);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.LeaveRequestId, e.StepOrder });
        _ = builder.HasIndex(e => new { e.TenantId, e.Decision });
    }
}
