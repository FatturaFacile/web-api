// <copyright file="TenantLetterheadProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TenantLetterheadProfile"/> to the tenant_letterhead_profiles table.</summary>
public sealed class TenantLetterheadProfileConfiguration : IEntityTypeConfiguration<TenantLetterheadProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TenantLetterheadProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tenant_letterhead_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BrandName).HasMaxLength(120);
        _ = builder.Property(e => e.LogoAssetPath).HasMaxLength(255);
        _ = builder.Property(e => e.SecondaryLogoPath).HasMaxLength(255);
        _ = builder.Property(e => e.HeaderHtmlJson);
        _ = builder.Property(e => e.FooterHtmlJson);
        _ = builder.Property(e => e.PrimaryColorHex).HasMaxLength(7);
        _ = builder.Property(e => e.AccentColorHex).HasMaxLength(7);
        _ = builder.Property(e => e.IbanChf).HasMaxLength(34);
        _ = builder.Property(e => e.IbanEur).HasMaxLength(34);
        _ = builder.Property(e => e.QrIban).HasMaxLength(34);
        _ = builder.Property(e => e.IsDefault);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
