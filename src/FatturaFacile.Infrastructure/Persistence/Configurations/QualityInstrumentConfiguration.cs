// <copyright file="QualityInstrumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityInstrument"/>.</summary>
public sealed class QualityInstrumentConfiguration : IEntityTypeConfiguration<QualityInstrument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QualityInstrument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_instruments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.SerialNumber).HasMaxLength(80);
        _ = builder.Property(e => e.Manufacturer).HasMaxLength(120);
        _ = builder.Property(e => e.Location).HasMaxLength(120);
        _ = builder.Property(e => e.Unit).HasMaxLength(20);
        _ = builder.Property(e => e.RangeMin).HasPrecision(18, 5);
        _ = builder.Property(e => e.RangeMax).HasPrecision(18, 5);
        _ = builder.Property(e => e.Tolerance).HasPrecision(18, 5);
        _ = builder.Property(e => e.CalibrationIntervalDays);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.LastCalibratedOn);
        _ = builder.Property(e => e.NextDueOn);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.NextDueOn });
    }
}
