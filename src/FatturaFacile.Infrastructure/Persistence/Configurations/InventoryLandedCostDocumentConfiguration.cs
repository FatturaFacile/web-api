// <copyright file="InventoryLandedCostDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryLandedCostDocument"/> to "inventory_landed_cost_documents".
/// </summary>
public sealed class InventoryLandedCostDocumentConfiguration : IEntityTypeConfiguration<InventoryLandedCostDocument>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<InventoryLandedCostDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_landed_cost_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Number).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CostType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.AllocationKey).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ExchangeRate).HasPrecision(18, 8);
        _ = builder.Property(e => e.TotalAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.DocumentDate);
        _ = builder.Property(e => e.SupplierInvoiceId);
        _ = builder.Property(e => e.Notes).HasMaxLength(InventoryLandedCostDocument.NotesMaxLength);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.RevaluationId);
        _ = builder.Property(e => e.AppliedAt);
        _ = builder.Property(e => e.AppliedBy);
        _ = builder.Property(e => e.ReversalOfId);
        _ = builder.Property(e => e.ReversedAt);
        _ = builder.Property(e => e.ReversedBy);
        _ = builder.Property(e => e.ReversalReason).HasMaxLength(500);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
