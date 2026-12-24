// <copyright file="TaxMatrixRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiCountryTaxEngine;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxMatrixRule"/> to the tax_rule_matrices table.</summary>
public sealed class TaxMatrixRuleConfiguration : IEntityTypeConfiguration<TaxMatrixRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxMatrixRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tax_rule_matrices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.RuleCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.SellerCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.BuyerCountry).HasMaxLength(2);
        _ = builder.Property(e => e.BuyerCountryGroup).HasMaxLength(20);
        _ = builder.Property(e => e.BuyerType).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.VatValidationStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ProductCategory).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Regime).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.RateType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Uncl5305CategoryCode).HasMaxLength(5).IsRequired();
        _ = builder.Property(e => e.NaturaIvaCode).HasMaxLength(10);
        _ = builder.Property(e => e.VatexCode).HasMaxLength(30);
        _ = builder.Property(e => e.ExemptionReasonKey).HasMaxLength(150);
        _ = builder.Property(e => e.LegalNoticeKey).HasMaxLength(150);
        _ = builder.Property(e => e.ThresholdAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ThresholdCurrency).HasMaxLength(3);
        _ = builder.Property(e => e.Priority);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.SellerCountry, e.IsActive, e.Priority });
    }
}
