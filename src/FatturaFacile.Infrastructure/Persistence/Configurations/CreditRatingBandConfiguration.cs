// <copyright file="CreditRatingBandConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CreditRatingBand"/> to the Laravel table "credit_rating_bands".</summary>
public sealed class CreditRatingBandConfiguration : IEntityTypeConfiguration<CreditRatingBand>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CreditRatingBand> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("credit_rating_bands");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.MinScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.MaxScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.RiskLevel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LimitMultiplier).HasPrecision(6, 2);
        _ = builder.Property(e => e.LimitCeiling).HasPrecision(15, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.MinScore });
    }
}
