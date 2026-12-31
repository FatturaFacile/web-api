// <copyright file="TaxJurisdictionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiCountryTaxEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxJurisdiction"/> to the tax_jurisdictions table.</summary>
public sealed class TaxJurisdictionConfiguration : IEntityTypeConfiguration<TaxJurisdiction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxJurisdiction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tax_jurisdictions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.CountryCode).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.RegionCode).HasMaxLength(10);
        _ = builder.Property(e => e.NameKey).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.CurrencyCode).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.IsEuMember);
        _ = builder.Property(e => e.IsEeaMember);
        _ = builder.Property(e => e.OssSupported);
        _ = builder.Property(e => e.IossSupported);
        _ = builder.Property(e => e.DistanceSellingThresholdEur).HasPrecision(15, 2);
        _ = builder.Property(e => e.MailOrderThresholdLocal).HasPrecision(15, 2);
        _ = builder.Property(e => e.PeppolSchemeId).HasMaxLength(20);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => e.CountryCode).IsUnique();
    }
}
