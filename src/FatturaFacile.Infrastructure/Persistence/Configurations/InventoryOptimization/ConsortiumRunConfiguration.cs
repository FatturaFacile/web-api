// <copyright file="ConsortiumRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.InventoryOptimization;

/// <summary>Mapping of <see cref="ConsortiumRun"/>.</summary>
public sealed class ConsortiumRunConfiguration : IEntityTypeConfiguration<ConsortiumRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsortiumRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchasing_consortium_runs");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.AllocationMethod).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.PurchaseRequisitionNumber).HasMaxLength(100);
        _ = builder.Property(e => e.TotalQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.BaseAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.SavingsAmount).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.ConsortiumId, e.RunDate });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
