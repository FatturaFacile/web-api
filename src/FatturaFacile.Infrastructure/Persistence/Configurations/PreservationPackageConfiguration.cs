// <copyright file="PreservationPackageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PreservationPackage"/> to the preservation_packages table.</summary>
public sealed class PreservationPackageConfiguration : IEntityTypeConfiguration<PreservationPackage>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PreservationPackage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("preservation_packages");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentClass).HasMaxLength(40);
        _ = builder.Property(e => e.Name).HasMaxLength(200);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.PeriodFrom);
        _ = builder.Property(e => e.PeriodTo);
        _ = builder.Property(e => e.ItemsCount);
        _ = builder.Property(e => e.TotalBytes);
        _ = builder.Property(e => e.RetentionYears);
        _ = builder.Property(e => e.RetentionSource).HasMaxLength(40);
        _ = builder.Property(e => e.RetentionUntil);
        _ = builder.Property(e => e.ManifestJson);
        _ = builder.Property(e => e.PackageHash).HasMaxLength(64);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.ClosedBy);
        _ = builder.Property(e => e.TimestampProvider).HasMaxLength(190);
        _ = builder.Property(e => e.TimestampToken);
        _ = builder.Property(e => e.TimestampQualified);
        _ = builder.Property(e => e.TimestampedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
