// <copyright file="ExchangeRateSyncRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps the runs of the rate providers to "exchange_rate_sync_runs".</summary>
public sealed class ExchangeRateSyncRunConfiguration : IEntityTypeConfiguration<ExchangeRateSyncRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExchangeRateSyncRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("exchange_rate_sync_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Ignore(r => r.IsActive);
        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.Provider).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.Trigger).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.RequestedBy);
        _ = builder.Property(r => r.StartedAt);
        _ = builder.Property(r => r.FinishedAt);
        _ = builder.Property(r => r.RatesCount);
        _ = builder.Property(r => r.DerivedCount);
        _ = builder.Property(r => r.LatestRateDate);
        _ = builder.Property(r => r.ErrorMessage).HasMaxLength(ExchangeRateSyncRun.ErrorMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.Provider, r.Status });
    }
}
