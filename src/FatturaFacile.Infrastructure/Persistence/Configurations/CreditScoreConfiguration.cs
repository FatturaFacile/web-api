// <copyright file="CreditScoreConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CreditScore"/> to the Laravel table "credit_scores".</summary>
public sealed class CreditScoreConfiguration : IEntityTypeConfiguration<CreditScore>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CreditScore> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("credit_scores");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.Score).HasPrecision(5, 2);
        _ = builder.Property(e => e.RatingBandId);
        _ = builder.Property(e => e.Rating).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.RiskLevel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Breakdown).IsRequired();
        _ = builder.Property(e => e.ScoredOn);
        _ = builder.Property(e => e.ScoredBy);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.ScoredOn });
    }
}
