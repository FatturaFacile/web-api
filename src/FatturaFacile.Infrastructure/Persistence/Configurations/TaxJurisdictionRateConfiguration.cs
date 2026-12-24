// <copyright file="TaxJurisdictionRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiCountryTaxEngine;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxJurisdictionRate"/> to the tax_rate_versions table.</summary>
public sealed class TaxJurisdictionRateConfiguration : IEntityTypeConfiguration<TaxJurisdictionRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxJurisdictionRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tax_rate_versions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.JurisdictionId);
        _ = builder.Property(e => e.RateType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.RatePercentage).HasPrecision(6, 3);
        _ = builder.Property(e => e.Uncl5305CategoryCode).HasMaxLength(5).IsRequired();
        _ = builder.Property(e => e.NaturaIvaCode).HasMaxLength(10);
        _ = builder.Property(e => e.VatexCode).HasMaxLength(30);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.DescriptionKey).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.LegalReference).HasMaxLength(255);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<TaxJurisdiction>().WithMany().HasForeignKey(e => e.JurisdictionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.JurisdictionId, e.RateType, e.ValidFrom });
    }
}
