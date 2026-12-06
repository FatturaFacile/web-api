// <copyright file="PurchaseRequisitionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PurchaseRequisition"/> to "purchase_requisitions".
/// </summary>
public sealed class PurchaseRequisitionConfiguration : IEntityTypeConfiguration<PurchaseRequisition>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseRequisition> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_requisitions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.RequisitionNumber).HasMaxLength(100).IsRequired();
        _ = builder.Property(r => r.Title).HasMaxLength(PurchaseRequisition.TitleMaxLength).IsRequired();
        _ = builder.Property(r => r.RequesterUserId).IsRequired();
        _ = builder.Property(r => r.Urgency).HasMaxLength(50).IsRequired();
        _ = builder.Property(r => r.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(r => r.TotalEstimatedAmount).HasPrecision(15, 2);
        _ = builder.Property(r => r.Status).HasMaxLength(50).IsRequired();
        _ = builder.Property(r => r.EconomicJustification);
        _ = builder.Property(r => r.BudgetCheckSnapshot);
        _ = builder.Property(r => r.ApprovalChain);
        _ = builder.Property(r => r.Notes);
        _ = builder.Property(r => r.RejectionReason);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.RequisitionNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(r => new { r.TenantId, r.Status, r.RequesterUserId });
    }
}
