// <copyright file="BenchmarkCorridorConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TransferPricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BenchmarkCorridor"/> to "tp_benchmark_corridors".</summary>
public sealed class BenchmarkCorridorConfiguration : IEntityTypeConfiguration<BenchmarkCorridor>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BenchmarkCorridor> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tp_benchmark_corridors");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.ServiceCategory).HasMaxLength(24).IsRequired();
        _ = builder.Property(c => c.TpMethod).HasMaxLength(20).IsRequired();
        _ = builder.Property(c => c.ProfitLevelIndicator).HasMaxLength(16).IsRequired();
        _ = builder.Property(c => c.FiscalYear);
        _ = builder.Property(c => c.JurisdictionAxis).HasMaxLength(12).IsRequired();
        _ = builder.Property(c => c.StudyReference).HasMaxLength(255).IsRequired();
        _ = builder.Property(c => c.SampleSize);
        _ = builder.Property(c => c.MinValue).HasPrecision(10, 4);
        _ = builder.Property(c => c.Q1Value).HasPrecision(10, 4);
        _ = builder.Property(c => c.MedianValue).HasPrecision(10, 4);
        _ = builder.Property(c => c.Q3Value).HasPrecision(10, 4);
        _ = builder.Property(c => c.MaxValue).HasPrecision(10, 4);
        _ = builder.Property(c => c.Notes);
        _ = builder.Property(c => c.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.TenantId, c.FiscalYear, c.ServiceCategory });
    }
}
