// <copyright file="AllocationDriverConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AllocationDriver"/> to the Laravel table "analytical_allocation_drivers".</summary>
public sealed class AllocationDriverConfiguration : IEntityTypeConfiguration<AllocationDriver>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AllocationDriver> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("analytical_allocation_drivers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.DriverType).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.Unit).HasMaxLength(24);
        _ = builder.Property(e => e.IsSystem);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
