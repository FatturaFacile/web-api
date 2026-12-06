// <copyright file="SbcOpportunityForecastConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcOpportunityForecast"/> to "sbc_opportunity_forecasts". The tenant cascades on delete.
/// </summary>
public sealed class SbcOpportunityForecastConfiguration : IEntityTypeConfiguration<SbcOpportunityForecast>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcOpportunityForecast> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_opportunity_forecasts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.DossierId).HasColumnName("dossier_id");
        _ = builder.Property(e => e.LeadId).HasColumnName("lead_id");
        _ = builder.Property(e => e.OpportunityCode).HasColumnName("opportunity_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Title).HasColumnName("title").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.KanbanStage).HasColumnName("kanban_stage").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.WinProbabilityPct).HasColumnName("win_probability_pct").HasPrecision(18, 2);
        _ = builder.Property(e => e.GrossAmount).HasColumnName("gross_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.WeightedAmount).HasColumnName("weighted_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ForecastCategory).HasColumnName("forecast_category").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.SalesQuotaTarget).HasColumnName("sales_quota_target").HasPrecision(18, 2);
        _ = builder.Property(e => e.QuotaAttainmentPct).HasColumnName("quota_attainment_pct").HasPrecision(18, 2);
        _ = builder.Property(e => e.OwnerName).HasColumnName("owner_name").HasMaxLength(255);
        _ = builder.Property(e => e.ExpectedCloseDate).HasColumnName("expected_close_date");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
