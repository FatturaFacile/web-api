// <copyright file="CurrencyTranslationRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CurrencyTranslationRun"/> to "cons_translation_runs".</summary>
public sealed class CurrencyTranslationRunConfiguration : IEntityTypeConfiguration<CurrencyTranslationRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CurrencyTranslationRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cons_translation_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PerimeterId);
        _ = builder.Property(e => e.NodeId);
        _ = builder.Property(e => e.LocalCurrency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.PresentationCurrency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.LinesJson).IsRequired();
        _ = builder.Property(e => e.OpeningLinesJson).IsRequired();
        _ = builder.Property(e => e.ClosingRate).HasPrecision(18, 8);
        _ = builder.Property(e => e.AverageRate).HasPrecision(18, 8);
        _ = builder.Property(e => e.HistoricalRate).HasPrecision(18, 8);
        _ = builder.Property(e => e.OpeningRate).HasPrecision(18, 8);
        _ = builder.Property(e => e.AssetsTranslated).HasPrecision(18, 4);
        _ = builder.Property(e => e.LiabilitiesTranslated).HasPrecision(18, 4);
        _ = builder.Property(e => e.EquityTranslated).HasPrecision(18, 4);
        _ = builder.Property(e => e.NetIncomeTranslated).HasPrecision(18, 4);
        _ = builder.Property(e => e.NetAssetsClosing).HasPrecision(18, 4);
        _ = builder.Property(e => e.Cta).HasPrecision(18, 4);
        _ = builder.HasOne<GroupPerimeter>().WithMany().HasForeignKey(e => e.PerimeterId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PerimeterId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
