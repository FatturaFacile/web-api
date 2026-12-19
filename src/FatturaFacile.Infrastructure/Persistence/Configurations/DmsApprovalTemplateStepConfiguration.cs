// <copyright file="DmsApprovalTemplateStepConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsApprovalTemplateStep"/> to the dms_approval_template_steps table.</summary>
public sealed class DmsApprovalTemplateStepConfiguration : IEntityTypeConfiguration<DmsApprovalTemplateStep>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsApprovalTemplateStep> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_approval_template_steps");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TemplateId);
        _ = builder.Property(e => e.Position);
        _ = builder.Property(e => e.Name).HasMaxLength(160);
        _ = builder.Property(e => e.ApproverType).HasMaxLength(20);
        _ = builder.Property(e => e.ApproverUserId);
        _ = builder.Property(e => e.ApproverRole).HasMaxLength(60);
        _ = builder.HasOne<DmsApprovalTemplate>().WithMany().HasForeignKey(e => e.TemplateId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TemplateId, e.Position });
    }
}
