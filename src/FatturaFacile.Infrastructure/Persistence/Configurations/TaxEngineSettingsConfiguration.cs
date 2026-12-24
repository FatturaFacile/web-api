// <copyright file="TaxEngineSettingsConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxEngineSettings"/> to the tax_engine_company_settings table.</summary>
public sealed class TaxEngineSettingsConfiguration : IEntityTypeConfiguration<TaxEngineSettings>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxEngineSettings> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tax_engine_company_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.FiscalCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.ViesActive);
        _ = builder.Property(e => e.VatIdentificationNumber).HasMaxLength(30);
        _ = builder.Property(e => e.OssVoluntaryOptIn);
        _ = builder.Property(e => e.IossRegistered);
        _ = builder.Property(e => e.IossNumber).HasMaxLength(20);
        _ = builder.Property(e => e.ChMailOrderOptIn);
        _ = builder.Property(e => e.ChMailOrderRegisteredAt);
        _ = builder.Property(e => e.EuB2cVolumeEurYtd).HasPrecision(14, 2);
        _ = builder.Property(e => e.ChMailOrderVolumeChfYtd).HasPrecision(14, 2);
        _ = builder.Property(e => e.VolumeYear);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId).IsUnique();
    }
}
