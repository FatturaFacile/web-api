// <copyright file="SbcCorporateWelfareConventionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcCorporateWelfareConvention"/> to "sbc_corporate_welfare_conventions". The tenant cascades on delete.
/// </summary>
public sealed class SbcCorporateWelfareConventionConfiguration : IEntityTypeConfiguration<SbcCorporateWelfareConvention>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcCorporateWelfareConvention> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_corporate_welfare_conventions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.PartnerDossierId).HasColumnName("partner_dossier_id");
        _ = builder.Property(e => e.ConventionCode).HasColumnName("convention_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.PartnerCompanyName).HasColumnName("partner_company_name").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.CorporateEmailDomain).HasColumnName("corporate_email_domain").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.EmployeeEmail).HasColumnName("employee_email").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.CralBadgeNumber).HasColumnName("cral_badge_number").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.DomainAndCralVerified).HasColumnName("domain_and_cral_verified");
        _ = builder.Property(e => e.WelfareRegime).HasColumnName("welfare_regime").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.VoucherProvider).HasColumnName("voucher_provider").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.GrossBasketAmount).HasColumnName("gross_basket_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.ConventionDiscountPct).HasColumnName("convention_discount_pct").HasPrecision(18, 2);
        _ = builder.Property(e => e.DiscountedNetAmount).HasColumnName("discounted_net_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.EmployerWelfareQuotaAmount).HasColumnName("employer_welfare_quota_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.EmployeeCopayQuotaAmount).HasColumnName("employee_copay_quota_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.RegimeAnnualLimit).HasColumnName("regime_annual_limit").HasPrecision(18, 2);
        _ = builder.Property(e => e.WithinStatutoryExemption).HasColumnName("within_statutory_exemption");
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Status).HasColumnName("status").HasMaxLength(255).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
