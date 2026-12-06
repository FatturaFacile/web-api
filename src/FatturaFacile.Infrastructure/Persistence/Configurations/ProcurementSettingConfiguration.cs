// <copyright file="ProcurementSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ProcurementSetting"/> to "procurement_settings".
/// </summary>
public sealed class ProcurementSettingConfiguration : IEntityTypeConfiguration<ProcurementSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProcurementSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("procurement_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.OverReceiptTolerancePercent).HasPrecision(5, 2);
        _ = builder.Property(s => s.UnderReceiptTolerancePercent).HasPrecision(5, 2);
        _ = builder.Property(s => s.PriceTolerancePercent).HasPrecision(5, 2);
        _ = builder.Property(s => s.PriceToleranceAmount).HasPrecision(18, 2);
        _ = builder.Property(s => s.BlockInvoiceOnMismatch);
        _ = builder.Property(s => s.LandedCostClearingAccountCode).HasMaxLength(ProcurementSetting.AccountCodeMaxLength).IsRequired();
        _ = builder.Property(s => s.BudgetEnforcementPolicy).HasMaxLength(50).IsRequired();
        _ = builder.Property(s => s.AutoGeneratePurchaseSuggestions);
        _ = builder.Property(s => s.AutoConvertSuggestionsToDraftPo);
        _ = builder.Property(s => s.UseForecastDemand);
        _ = builder.Property(s => s.ForecastExtraCoverDays);
        _ = builder.Property(s => s.NcrPenaltyMinor);
        _ = builder.Property(s => s.NcrPenaltyMajor);
        _ = builder.Property(s => s.NcrPenaltyCritical);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => s.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
