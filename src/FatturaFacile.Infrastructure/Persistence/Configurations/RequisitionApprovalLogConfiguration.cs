// <copyright file="RequisitionApprovalLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RequisitionApprovalLog"/> to "purchase_requisition_approval_logs".
/// </summary>
public sealed class RequisitionApprovalLogConfiguration : IEntityTypeConfiguration<RequisitionApprovalLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RequisitionApprovalLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_requisition_approval_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.ApprovalStepLevel);
        _ = builder.Property(l => l.Action).HasMaxLength(32).IsRequired();
        _ = builder.Property(l => l.Channel).HasMaxLength(32).IsRequired();
        _ = builder.Property(l => l.IpAddress).HasMaxLength(45);
        _ = builder.Property(l => l.UserAgent).HasMaxLength(500);
        _ = builder.Property(l => l.Comment);
        _ = builder.Property(l => l.Metadata);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseRequisition>().WithMany().HasForeignKey(l => l.PurchaseRequisitionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.PurchaseRequisitionId, l.ActedAt });
    }
}
