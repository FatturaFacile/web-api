// <copyright file="DmsApprovalDecisionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsApprovalDecision"/> to the dms_approval_decisions table.</summary>
public sealed class DmsApprovalDecisionConfiguration : IEntityTypeConfiguration<DmsApprovalDecision>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsApprovalDecision> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_approval_decisions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RequestId);
        _ = builder.Property(e => e.StepPosition);
        _ = builder.Property(e => e.StepName).HasMaxLength(160);
        _ = builder.Property(e => e.DecidedBy);
        _ = builder.Property(e => e.Decision).HasMaxLength(20);
        _ = builder.Property(e => e.Comment).HasMaxLength(1000);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.HasOne<DmsApprovalRequest>().WithMany().HasForeignKey(e => e.RequestId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.RequestId);
    }
}
