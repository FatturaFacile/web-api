// <copyright file="CorporateConsolidationRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CorporateConsolidationRun"/> to "consolidation_runs".</summary>
public sealed class CorporateConsolidationRunConfiguration : IEntityTypeConfiguration<CorporateConsolidationRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CorporateConsolidationRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("consolidation_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.PeriodStart);
        _ = builder.Property(e => e.PeriodEnd);
        _ = builder.Property(e => e.GroupCurrency).HasMaxLength(3).IsRequired();
        _ = builder.Property<IReadOnlyList<Guid>?>(nameof(CorporateConsolidationRun.CompanyIds)).HasJsonListConversion().IsRequired();
        _ = builder.Property(e => e.ExchangeRates).HasConversion(
            value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
            json => JsonSerializer.Deserialize<Dictionary<string, decimal>>(json, JsonSerializerOptions.Default) ?? new Dictionary<string, decimal>(StringComparer.Ordinal),
            new ValueComparer<IReadOnlyDictionary<string, decimal>>(
                (left, right) => left!.Count == right!.Count && !left.Except(right).Any(),
                value => value.Count,
                value => new Dictionary<string, decimal>(value, StringComparer.Ordinal)));
        _ = builder.Property(e => e.TotalRevenue).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalExpenses).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalAssets).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalLiabilities).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalEquity).HasPrecision(18, 4);
        _ = builder.Property(e => e.EliminatedTransactions);
        _ = builder.HasIndex(e => new { e.TenantId, e.CreatedAt });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
