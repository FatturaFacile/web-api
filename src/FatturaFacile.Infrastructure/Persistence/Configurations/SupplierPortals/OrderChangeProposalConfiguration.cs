// <copyright file="OrderChangeProposalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="OrderChangeProposal"/> to "sp_order_change_proposals".</summary>
public sealed class OrderChangeProposalConfiguration : IEntityTypeConfiguration<OrderChangeProposal>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OrderChangeProposal> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_order_change_proposals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.PurchaseOrderId);
        _ = builder.Property(e => e.RequestedByUserId);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.DecidedBy);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.WithdrawnAt);
        _ = builder.Property(e => e.ConfirmationId);
        _ = builder.Property(e => e.Status).HasMaxLength(10).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.HeaderNote).HasMaxLength(2000);
        _ = builder.Property(e => e.DecisionReason).HasMaxLength(2000);
        _ = builder.Property(e => e.OriginalTotalNet).HasPrecision(18, 2);
        _ = builder.Property(e => e.ProposedTotalNet).HasPrecision(18, 2);

        // One open proposal per order.
        _ = builder.HasIndex(e => new { e.TenantId, e.PurchaseOrderId }).IsUnique().HasFilter("deleted_at IS NULL AND status = 'PENDING'").HasDatabaseName("ux_sp_order_change_proposals_open");
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId, e.Status });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
