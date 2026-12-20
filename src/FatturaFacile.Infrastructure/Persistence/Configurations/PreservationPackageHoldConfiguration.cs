// <copyright file="PreservationPackageHoldConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PreservationPackageHold"/> to the preservation_package_holds table.</summary>
public sealed class PreservationPackageHoldConfiguration : IEntityTypeConfiguration<PreservationPackageHold>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PreservationPackageHold> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("preservation_package_holds");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PackageId);
        _ = builder.Property(e => e.Reason).HasMaxLength(500);
        _ = builder.Property(e => e.PlacedBy);
        _ = builder.Property(e => e.PlacedAt);
        _ = builder.Property(e => e.ReleasedBy);
        _ = builder.Property(e => e.ReleasedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.PackageId });
    }
}
