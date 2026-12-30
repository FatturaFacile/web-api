// <copyright file="TaxRavvedimentoTierRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxRavvedimentoTierRule"/> to the tpc_ravvedimento_tier_rules table.</summary>
public sealed class TaxRavvedimentoTierRuleConfiguration : IEntityTypeConfiguration<TaxRavvedimentoTierRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxRavvedimentoTierRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tpc_ravvedimento_tier_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ViolationFrom);
        _ = builder.Property(e => e.ViolationTo);
        _ = builder.Property(e => e.MinDays);
        _ = builder.Property(e => e.MaxDays);
        _ = builder.Property(e => e.Regime).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Code).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Tier).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.LegalReference).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.PercentPerDay).HasPrecision(8, 4);
        _ = builder.Property(e => e.FixedPercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.BaseSanctionPercent).HasPrecision(8, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.Regime, e.MinDays }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
