// <copyright file="ConsortiumAllocationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.InventoryOptimization;

/// <summary>Mapping of <see cref="ConsortiumAllocation"/>.</summary>
public sealed class ConsortiumAllocationConfiguration : IEntityTypeConfiguration<ConsortiumAllocation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsortiumAllocation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchasing_consortium_allocations");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.DemandQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.BaseAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 4);
        _ = builder.HasIndex(e => e.RunId);
        _ = builder.HasIndex(e => e.MemberTenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
