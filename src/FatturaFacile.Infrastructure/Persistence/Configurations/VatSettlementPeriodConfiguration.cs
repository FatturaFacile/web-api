// <copyright file="VatSettlementPeriodConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="VatSettlementPeriod"/> to the Laravel table "vat_settlement_periods": the link to the VAT settlement is cleared
/// when the settlement is deleted.
/// </summary>
public sealed class VatSettlementPeriodConfiguration : IEntityTypeConfiguration<VatSettlementPeriod>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<VatSettlementPeriod> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("vat_settlement_periods");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.VatSettlementId);
        _ = builder.Property(p => p.Jurisdiction).HasMaxLength(VatSettlementPeriod.CodeMaxLength).IsRequired();
        _ = builder.Property(p => p.PeriodType).HasMaxLength(VatSettlementPeriod.CodeMaxLength).IsRequired();
        _ = builder.Property(p => p.PeriodFrom);
        _ = builder.Property(p => p.PeriodTo);
        _ = builder.Property(p => p.Regime).HasMaxLength(VatSettlementPeriod.CodeMaxLength);
        _ = builder.Property(p => p.Basis).HasMaxLength(VatSettlementPeriod.CodeMaxLength);
        _ = builder.Property(p => p.CalculationJson).HasColumnName("calculation").IsRequired();
        _ = builder.Property(p => p.PayableAmount).HasPrecision(18, VatSettlementPeriod.AmountDecimals);
        _ = builder.Property(p => p.Status).HasMaxLength(VatSettlementPeriod.CodeMaxLength).IsRequired();
        _ = builder.Property(p => p.LockedAt);
        _ = builder.Property(p => p.LockedBy);
        _ = builder.Property(p => p.FiledAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<VatSettlement>().WithMany().HasForeignKey(p => p.VatSettlementId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(p => new { p.TenantId, p.PeriodType, p.PeriodFrom, p.PeriodTo });
    }
}
