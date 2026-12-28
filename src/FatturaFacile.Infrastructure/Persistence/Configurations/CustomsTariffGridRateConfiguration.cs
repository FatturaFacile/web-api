// <copyright file="CustomsTariffGridRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsTariffGridRate"/> to the customs_tariff_grid_rates table.</summary>
public sealed class CustomsTariffGridRateConfiguration : IEntityTypeConfiguration<CustomsTariffGridRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsTariffGridRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_tariff_grid_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TariffGridId);
        _ = builder.Property(e => e.DestinationCountry).HasMaxLength(2);
        _ = builder.Property(e => e.MinWeightKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.MaxWeightKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.MinVolumeM3).HasPrecision(12, 3);
        _ = builder.Property(e => e.MaxVolumeM3).HasPrecision(12, 3);
        _ = builder.Property(e => e.Basis).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Rate).HasPrecision(15, 4);
        _ = builder.Property(e => e.MinimumCharge).HasPrecision(15, 2);
        _ = builder.HasOne<CustomsTariffGrid>().WithMany().HasForeignKey(e => e.TariffGridId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.TariffGridId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
