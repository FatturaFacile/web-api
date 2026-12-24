// <copyright file="TaxEngineVatRateIntervalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxEngineVatRateInterval"/> to the tax_engine_vat_rate_intervals table.</summary>
public sealed class TaxEngineVatRateIntervalConfiguration : IEntityTypeConfiguration<TaxEngineVatRateInterval>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxEngineVatRateInterval> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tax_engine_vat_rate_intervals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.VatCodeId);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.Rate).HasPrecision(6, 3);
        _ = builder.Property(e => e.EstvFormCode).HasMaxLength(10);
        _ = builder.Property(e => e.SdiNaturaCode).HasMaxLength(10);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<TaxEngineVatCode>().WithMany().HasForeignKey(e => e.VatCodeId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.VatCodeId, e.ValidFrom });
    }
}
