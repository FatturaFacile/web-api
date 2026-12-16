// <copyright file="CurrencySettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Settings;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps the currency settings of a company to "currency_settings".</summary>
public sealed class CurrencySettingConfiguration : IEntityTypeConfiguration<CurrencySetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CurrencySetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("currency_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.ActiveCurrencies).HasConversion(PrivacyJsonConversions.StringListConverter, PrivacyJsonConversions.StringListComparer);
        _ = builder.Property(s => s.AlertThresholdPercent).HasPrecision(5, 2);
        _ = builder.Property(s => s.UnrealizedGainTreatment).HasMaxLength(20).IsRequired();
        _ = builder.Property(s => s.VatRateMethod).HasMaxLength(20).IsRequired();
        _ = builder.Property(s => s.VatMethodChangedAt);
        _ = builder.Property(s => s.UnrealizedGainAccountId);
        _ = builder.Property(s => s.UnrealizedLossAccountId);
        _ = builder.Property(s => s.UnrealizedGainProvisionAccountId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => s.TenantId);
    }
}
