// <copyright file="PurchaseDraftExecutionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.InventoryOptimization;

/// <summary>Mapping of <see cref="PurchaseDraftExecution"/>.</summary>
public sealed class PurchaseDraftExecutionConfiguration : IEntityTypeConfiguration<PurchaseDraftExecution>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseDraftExecution> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_purchase_draft_executions");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.ItemSku).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.ItemName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.PurchaseRequisitionNumber).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.EstimatedUnitPrice).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.SafetyStockCalculationId }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
