// <copyright file="RtiSerializedUnitConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ReturnableItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ReturnableItems;

/// <summary>
/// Mapping of <see cref="RtiSerializedUnit"/>.
/// </summary>
public sealed class RtiSerializedUnitConfiguration : IEntityTypeConfiguration<RtiSerializedUnit>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RtiSerializedUnit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rti_serialized_units");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SerialNumber).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.QrCode).HasMaxLength(120);
        _ = builder.Property(e => e.RfidEpc).HasMaxLength(64);
        _ = builder.Property(e => e.Status).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.HolderType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LastHazardClass).HasMaxLength(40);
        _ = builder.Property(e => e.AllergenFlags).HasMaxLength(900);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.SerialNumber });
        _ = builder.HasIndex(e => new { e.TenantId, e.RfidEpc });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ContainerTypeId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
