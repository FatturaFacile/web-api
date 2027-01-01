// <copyright file="PurchasingConsortiumConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.InventoryOptimization;

/// <summary>Mapping of <see cref="PurchasingConsortium"/>.</summary>
public sealed class PurchasingConsortiumConfiguration : IEntityTypeConfiguration<PurchasingConsortium>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchasingConsortium> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchasing_consortia");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.AllocationMethod).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
