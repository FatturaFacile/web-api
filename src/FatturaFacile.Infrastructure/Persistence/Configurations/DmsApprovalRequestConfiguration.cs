// <copyright file="DmsApprovalRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsApprovalRequest"/> to the dms_approval_requests table.</summary>
public sealed class DmsApprovalRequestConfiguration : IEntityTypeConfiguration<DmsApprovalRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsApprovalRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_approval_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentId);
        _ = builder.Property(e => e.DocumentVersionId);
        _ = builder.Property(e => e.TemplateId);
        _ = builder.Property(e => e.TemplateName).HasMaxLength(160);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.CurrentStep);
        _ = builder.Property(e => e.TotalSteps);
        _ = builder.Property(e => e.RequestedBy);
        _ = builder.Property(e => e.Note).HasMaxLength(1000);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.WorkflowInstanceId);
        _ = builder.HasOne<DmsDocument>().WithMany().HasForeignKey(e => e.DocumentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.DocumentId, e.Status });
        _ = builder.HasIndex(e => e.TemplateId);
    }
}
