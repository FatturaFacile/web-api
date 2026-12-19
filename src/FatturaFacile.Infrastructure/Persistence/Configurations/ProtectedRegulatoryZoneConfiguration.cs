// <copyright file="ProtectedRegulatoryZoneConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ProtectedRegulatoryZone"/> to the protected_regulatory_zones table.</summary>
public sealed class ProtectedRegulatoryZoneConfiguration : IEntityTypeConfiguration<ProtectedRegulatoryZone>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProtectedRegulatoryZone> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("protected_regulatory_zones");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TemplateId);
        _ = builder.Property(e => e.ZoneType).HasMaxLength(60);
        _ = builder.Property(e => e.LockedDimensionsMm);
        _ = builder.Property(e => e.EnforcedFontFamily).HasMaxLength(60);
        _ = builder.Property(e => e.PerforationScissorsLineEnabled);
        _ = builder.Property(e => e.IsLocked);
        _ = builder.HasIndex(e => new { e.TemplateId, e.ZoneType });
    }
}
