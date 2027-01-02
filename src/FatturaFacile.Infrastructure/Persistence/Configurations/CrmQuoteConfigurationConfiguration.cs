// <copyright file="CrmQuoteConfigurationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmQuoteConfiguration"/> to "crm_quote_configurations".</summary>
public sealed class CrmQuoteConfigurationConfiguration : IEntityTypeConfiguration<CrmQuoteConfiguration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmQuoteConfiguration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_quote_configurations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(12, 3);
        _ = builder.Property(e => e.UnitPrice).HasPrecision(15, 4);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.RuleDiscountPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.ExtraDiscountPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.DiscountPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.NetTotal).HasPrecision(15, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RequiredApproverRole).HasMaxLength(30);
        _ = builder.Property(e => e.DecisionReason).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => e.ProductConfigurationId);
        _ = builder.HasOne<CrmOpportunity>().WithMany().HasForeignKey(e => e.OpportunityId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<CrmPartner>().WithMany().HasForeignKey(e => e.PartnerId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
