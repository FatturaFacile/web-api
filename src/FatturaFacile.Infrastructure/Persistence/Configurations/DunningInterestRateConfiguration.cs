// <copyright file="DunningInterestRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DunningInterestRate"/> to the Laravel table "dc_interest_rates".</summary>
public sealed class DunningInterestRateConfiguration : IEntityTypeConfiguration<DunningInterestRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DunningInterestRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dc_interest_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.BaseRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.MarkupPercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.EffectiveFrom);
        _ = builder.Property(e => e.EffectiveTo);
        _ = builder.Property(e => e.Notes).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.Jurisdiction, e.EffectiveFrom });
    }
}
