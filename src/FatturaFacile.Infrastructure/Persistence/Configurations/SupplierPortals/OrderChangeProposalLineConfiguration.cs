// <copyright file="OrderChangeProposalLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="OrderChangeProposalLine"/> to "sp_order_change_proposal_lines".</summary>
public sealed class OrderChangeProposalLineConfiguration : IEntityTypeConfiguration<OrderChangeProposalLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OrderChangeProposalLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_order_change_proposal_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ProposalId);
        _ = builder.Property(e => e.PurchaseOrderLineId);
        _ = builder.Property(e => e.LineNumber);
        _ = builder.Property(e => e.OriginalDeliveryDate);
        _ = builder.Property(e => e.ProposedDeliveryDate);
        _ = builder.Property(e => e.Description).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Uom).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Note).HasMaxLength(1000);
        _ = builder.Property(e => e.OriginalQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.OriginalUnitPrice).HasPrecision(18, 4);
        _ = builder.Property(e => e.ProposedQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.ProposedUnitPrice).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProposalId });
        _ = builder.HasOne<OrderChangeProposal>().WithMany().HasForeignKey(e => e.ProposalId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
