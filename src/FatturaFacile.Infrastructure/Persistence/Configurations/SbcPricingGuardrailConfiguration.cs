// <copyright file="SbcPricingGuardrailConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcPricingGuardrail"/> to "sbc_pricing_guardrails". The tenant cascades on delete.
/// </summary>
public sealed class SbcPricingGuardrailConfiguration : IEntityTypeConfiguration<SbcPricingGuardrail>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcPricingGuardrail> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_pricing_guardrails");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.RuleCode).HasColumnName("rule_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.CustomerSegment).HasColumnName("customer_segment").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.BaseUnitPrice).HasColumnName("base_unit_price").HasPrecision(18, 4);
        _ = builder.Property(e => e.UnitCost).HasColumnName("unit_cost").HasPrecision(18, 4);
        _ = builder.Property(e => e.CascadingDiscounts).HasColumnName("cascading_discounts");
        _ = builder.Property(e => e.TierBreaks).HasColumnName("tier_breaks");
        _ = builder.Property(e => e.PromoCode).HasColumnName("promo_code").HasMaxLength(255);
        _ = builder.Property(e => e.PromoDiscountPct).HasColumnName("promo_discount_pct").HasPrecision(18, 2);
        _ = builder.Property(e => e.ResolvedNetPrice).HasColumnName("resolved_net_price").HasPrecision(18, 4);
        _ = builder.Property(e => e.CalculatedMarginPct).HasColumnName("calculated_margin_pct").HasPrecision(18, 2);
        _ = builder.Property(e => e.MinMarginPct).HasColumnName("min_margin_pct").HasPrecision(18, 2);
        _ = builder.Property(e => e.GuardrailBreached).HasColumnName("guardrail_breached");
        _ = builder.Property(e => e.ApprovalStatus).HasColumnName("approval_status").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ApprovedByName).HasColumnName("approved_by_name").HasMaxLength(255);
        _ = builder.Property(e => e.BreachAuditLog).HasColumnName("breach_audit_log");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
