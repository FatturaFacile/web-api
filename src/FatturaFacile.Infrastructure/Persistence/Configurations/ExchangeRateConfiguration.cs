// <copyright file="ExchangeRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ExchangeRate"/> to "exchange_rates" (Laravel model "App\Models\ExchangeRate").
/// </summary>
public sealed class ExchangeRateConfiguration : IEntityTypeConfiguration<ExchangeRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExchangeRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("exchange_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Ignore(r => r.IsReferenceRate);
        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.Source).HasMaxLength(3).IsRequired();
        _ = builder.Property(r => r.Target).HasMaxLength(3).IsRequired();
        _ = builder.Property(r => r.Rate).HasPrecision(18, ExchangeRate.RateDecimals);
        _ = builder.Property(r => r.EffectiveDate);
        _ = builder.Property(r => r.RateType).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.RateSource).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.IsDerived);
        _ = builder.Property(r => r.Version);
        _ = builder.Property(r => r.SupersededBy);
        _ = builder.Property(r => r.Reason);
        _ = builder.Property(r => r.ContractReference).HasMaxLength(255);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => r.Source);
        _ = builder.HasIndex(r => r.Target);
        _ = builder.HasIndex(r => r.TenantId);
    }
}
