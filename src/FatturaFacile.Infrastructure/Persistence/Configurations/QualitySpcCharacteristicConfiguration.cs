// <copyright file="QualitySpcCharacteristicConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualitySpcCharacteristic"/>.</summary>
public sealed class QualitySpcCharacteristicConfiguration : IEntityTypeConfiguration<QualitySpcCharacteristic>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QualitySpcCharacteristic> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_spc_characteristics");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.Unit).HasMaxLength(20);
        _ = builder.Property(e => e.LowerSpecLimit).HasPrecision(18, 5);
        _ = builder.Property(e => e.UpperSpecLimit).HasPrecision(18, 5);
        _ = builder.Property(e => e.Target).HasPrecision(18, 5);
        _ = builder.Property(e => e.SubgroupSize);
        _ = builder.Property(e => e.InstrumentId);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
