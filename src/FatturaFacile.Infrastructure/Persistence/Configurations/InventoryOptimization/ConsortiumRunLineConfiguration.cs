// <copyright file="ConsortiumRunLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.InventoryOptimization;

/// <summary>Mapping of <see cref="ConsortiumRunLine"/>.</summary>
public sealed class ConsortiumRunLineConfiguration : IEntityTypeConfiguration<ConsortiumRunLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsortiumRunLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchasing_consortium_run_lines");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.ItemSku).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.ItemName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.TotalQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.BaseUnitPrice).HasPrecision(18, 4);
        _ = builder.Property(e => e.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(e => e.PriceBreakMinQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.BaseAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalAmount).HasPrecision(18, 4);
        _ = builder.HasIndex(e => e.RunId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
