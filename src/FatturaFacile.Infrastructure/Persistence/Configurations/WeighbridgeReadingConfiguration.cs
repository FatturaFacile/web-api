// <copyright file="WeighbridgeReadingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WeighbridgeReading"/> to "weighbridge_readings".
/// </summary>
public sealed class WeighbridgeReadingConfiguration : IEntityTypeConfiguration<WeighbridgeReading>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<WeighbridgeReading> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("weighbridge_readings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DeviceCode).HasMaxLength(WeighbridgeReading.DeviceMaxLength).IsRequired();
        _ = builder.Property(e => e.WeightKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.IsStable);
        _ = builder.Property(e => e.ReadAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.DeviceCode, e.ReadAt });
    }
}
