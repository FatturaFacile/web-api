// <copyright file="PortfolioStampRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PortfolioStampRule"/> to the Laravel table "portfolio_stamp_rules".
/// </summary>
public sealed class PortfolioStampRuleConfiguration : IEntityTypeConfiguration<PortfolioStampRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PortfolioStampRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("portfolio_stamp_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.EffectType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.RatePerMille).HasPrecision(7, 3);
        _ = builder.Property(e => e.RoundingUnit).HasPrecision(12, 2);
        _ = builder.Property(e => e.MinAmount).HasPrecision(12, 2);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.LegalReference).HasMaxLength(160);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Country, e.EffectType });
    }
}
