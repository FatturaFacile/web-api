// <copyright file="TaxEngineExchangeRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxEngineExchangeRate"/> to the tax_engine_exchange_rates table.</summary>
public sealed class TaxEngineExchangeRateConfiguration : IEntityTypeConfiguration<TaxEngineExchangeRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxEngineExchangeRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tax_engine_exchange_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RateDate);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.RatePerEur).HasPrecision(14, 6);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.RateDate, e.Currency }).IsUnique();
    }
}
