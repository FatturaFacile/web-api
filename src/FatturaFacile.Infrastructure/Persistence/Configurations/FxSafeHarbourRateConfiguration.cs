// <copyright file="FxSafeHarbourRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxSafeHarbourRate"/> to the Laravel table "fxh_estv_safe_harbour_rates".</summary>
public sealed class FxSafeHarbourRateConfiguration : IEntityTypeConfiguration<FxSafeHarbourRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxSafeHarbourRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_estv_safe_harbour_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.MinLendingRate).HasPrecision(8, 4);
        _ = builder.Property(e => e.MaxBorrowingRate).HasPrecision(8, 4);
        _ = builder.Property(e => e.CircularReference).HasMaxLength(160);
        _ = builder.Property(e => e.Notes).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear, e.Currency, e.Direction, e.Category }).IsUnique();
    }
}
