// <copyright file="CrmPricingRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmPricingRule"/> to "crm_pricing_rules".</summary>
public sealed class CrmPricingRuleConfiguration : IEntityTypeConfiguration<CrmPricingRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmPricingRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_pricing_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.RuleType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.MinQuantity).HasPrecision(12, 3);
        _ = builder.Property(e => e.PartnerTierCode).HasMaxLength(40);
        _ = builder.Property(e => e.DiscountPercent).HasPrecision(5, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.IsActive });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
