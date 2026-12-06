// <copyright file="SbcGdoRebateAgreementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcGdoRebateAgreement"/> to "sbc_gdo_rebate_agreements". The tenant cascades on delete.
/// </summary>
public sealed class SbcGdoRebateAgreementConfiguration : IEntityTypeConfiguration<SbcGdoRebateAgreement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcGdoRebateAgreement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_gdo_rebate_agreements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.DossierId).HasColumnName("dossier_id");
        _ = builder.Property(e => e.SettlementCreditNoteId).HasColumnName("settlement_credit_note_id");
        _ = builder.Property(e => e.AgreementCode).HasColumnName("agreement_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.GdoChainName).HasColumnName("gdo_chain_name").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ContractYear).HasColumnName("contract_year");
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.TierBrackets).HasColumnName("tier_brackets");
        _ = builder.Property(e => e.SellInVolumeAmount).HasColumnName("sell_in_volume_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.SellOutPromoContribution).HasColumnName("sell_out_promo_contribution").HasPrecision(18, 2);
        _ = builder.Property(e => e.ResolvedTierRatePct).HasColumnName("resolved_tier_rate_pct").HasPrecision(18, 2);
        _ = builder.Property(e => e.AnnualPfaRebateAmount).HasColumnName("annual_pfa_rebate_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.MonthlyAccrualRateo).HasColumnName("monthly_accrual_rateo").HasPrecision(18, 2);
        _ = builder.Property(e => e.AccruedMonthsCount).HasColumnName("accrued_months_count");
        _ = builder.Property(e => e.TotalProvisionedAccrual).HasColumnName("total_provisioned_accrual").HasPrecision(18, 2);
        _ = builder.Property(e => e.SettlementStatus).HasColumnName("settlement_status").HasMaxLength(255).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
