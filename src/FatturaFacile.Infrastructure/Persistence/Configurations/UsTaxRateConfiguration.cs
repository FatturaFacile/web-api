// <copyright file="UsTaxRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="UsTaxRate"/> to the Laravel table "us_tax_rates": the rates go with their jurisdiction (cascade).
/// </summary>
public sealed class UsTaxRateConfiguration : IEntityTypeConfiguration<UsTaxRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<UsTaxRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("us_tax_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.JurisdictionId).IsRequired();
        _ = builder.Property(e => e.RatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.EffectiveFrom);
        _ = builder.Property(e => e.EffectiveTo);
        _ = builder.Property(e => e.AppliesToShipping);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<UsTaxJurisdiction>().WithMany().HasForeignKey(e => e.JurisdictionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.JurisdictionId);
    }
}
