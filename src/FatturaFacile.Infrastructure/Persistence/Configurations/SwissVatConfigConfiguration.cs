// <copyright file="SwissVatConfigConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SwissVat;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SwissVatConfig"/> to the Laravel table "swiss_vat_configs": the Swiss VAT settings of a tenant.
/// </summary>
public sealed class SwissVatConfigConfiguration : IEntityTypeConfiguration<SwissVatConfig>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SwissVatConfig> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("swiss_vat_configs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UidMwst).HasMaxLength(SwissVatConfig.UidMaxLength);
        _ = builder.Property(e => e.AccountingMethod).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ConsiderationBasis).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ReportingFrequency).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SssRatePrimary).HasPrecision(5, 2);
        _ = builder.Property(e => e.SssRateSecondary).HasPrecision(5, 2);
        _ = builder.Property(e => e.SssSectorPrimary).HasMaxLength(SwissVatConfig.SectorMaxLength);
        _ = builder.Property(e => e.SssSectorSecondary).HasMaxLength(SwissVatConfig.SectorMaxLength);
        _ = builder.Property(e => e.RoundingMode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.AutoDetectBezugsteuer);
        _ = builder.Property(e => e.BezugsteuerThresholdChf).HasPrecision(18, 2);
        _ = builder.Property(e => e.DefaultCurrency).HasMaxLength(SwissVatConfig.CurrencyLength).IsRequired();
        _ = builder.Property(e => e.Canton).HasMaxLength(SwissVatConfig.CantonMaxLength);
        _ = builder.Property(e => e.GlAccountsJson).HasColumnName("gl_accounts");

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
