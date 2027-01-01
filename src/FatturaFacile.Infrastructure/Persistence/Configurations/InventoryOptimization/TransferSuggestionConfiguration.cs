// <copyright file="TransferSuggestionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.InventoryOptimization;

/// <summary>Mapping of <see cref="TransferSuggestion"/>.</summary>
public sealed class TransferSuggestionConfiguration : IEntityTypeConfiguration<TransferSuggestion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TransferSuggestion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_transfer_suggestions");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.ItemSku).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.ItemName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.GeneratedTransferNumber).HasMaxLength(100);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(500);
        _ = builder.Property(e => e.SuggestedQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.SourceAvailableQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.SourceExcessQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.DestinationCurrentQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.DestinationRop).HasPrecision(18, 4);
        _ = builder.Property(e => e.EstimatedTransferCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.EstimatedPoSavings).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
