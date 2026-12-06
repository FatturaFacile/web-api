// <copyright file="RequisitionDocumentLinkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RequisitionDocumentLink"/> to "purchase_requisition_document_links".
/// </summary>
public sealed class RequisitionDocumentLinkConfiguration : IEntityTypeConfiguration<RequisitionDocumentLink>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RequisitionDocumentLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_requisition_document_links");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.TargetDocumentType).HasMaxLength(32).IsRequired();
        _ = builder.Property(l => l.TargetDocumentNumber).HasMaxLength(100).IsRequired();
        _ = builder.Property(l => l.ConvertedQuantity).HasPrecision(12, 4);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseRequisition>().WithMany().HasForeignKey(l => l.PurchaseRequisitionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseRequisitionLine>().WithMany().HasForeignKey(l => l.PurchaseRequisitionLineId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => new { l.TenantId, l.TargetDocumentType, l.TargetDocumentId });
    }
}
