// <copyright file="CreditScorecardFactorConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CreditScorecardFactor"/> to the Laravel table "credit_scorecard_factors".</summary>
public sealed class CreditScorecardFactorConfiguration : IEntityTypeConfiguration<CreditScorecardFactor>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CreditScorecardFactor> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("credit_scorecard_factors");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.Source).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Weight).HasPrecision(6, 2);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.SortOrder);
        _ = builder.HasIndex(e => new { e.TenantId, e.IsActive });
    }
}
