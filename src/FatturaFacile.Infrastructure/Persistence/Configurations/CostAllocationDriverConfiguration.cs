// <copyright file="CostAllocationDriverConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CostAllocationDriver"/> to the Laravel table "cost_allocation_drivers".</summary>
public sealed class CostAllocationDriverConfiguration : IEntityTypeConfiguration<CostAllocationDriver>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CostAllocationDriver> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cost_allocation_drivers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.UnitOfMeasure).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SourceModule).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DriverType).HasMaxLength(20).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
