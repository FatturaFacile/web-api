// <copyright file="ForecastScenarioConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ForecastScenario"/> to the Laravel table "forecast_scenarios". The code is unique in the tenant.
/// </summary>
public sealed class ForecastScenarioConfiguration : IEntityTypeConfiguration<ForecastScenario>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ForecastScenario> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("forecast_scenarios");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(ForecastScenario.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(ForecastScenario.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(ForecastScenario.DescriptionMaxLength);
        _ = builder.Property(e => e.IsBaseline);
        _ = builder.Property(e => e.CollectionDelayDays);
        _ = builder.Property(e => e.DisbursementAccelerationDays);
        _ = builder.Property(e => e.SalesGrowthFactor).HasPrecision(5, 4);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
