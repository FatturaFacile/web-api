// <copyright file="ConsortiumPriceBreakConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.InventoryOptimization;

/// <summary>Mapping of <see cref="ConsortiumPriceBreak"/>.</summary>
public sealed class ConsortiumPriceBreakConfiguration : IEntityTypeConfiguration<ConsortiumPriceBreak>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsortiumPriceBreak> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchasing_consortium_price_breaks");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.ItemSku).HasMaxLength(100);
        _ = builder.Property(e => e.MinQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.UnitPrice).HasPrecision(18, 4);
        _ = builder.HasIndex(e => e.ConsortiumId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
