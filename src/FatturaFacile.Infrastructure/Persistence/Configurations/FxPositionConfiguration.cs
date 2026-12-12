// <copyright file="FxPositionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="FxPosition"/> to the Laravel table "fx_positions": one per currency and day.
/// </summary>
public sealed class FxPositionConfiguration : IEntityTypeConfiguration<FxPosition>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxPosition> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fx_positions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.AsOfDate).IsRequired();
        _ = builder.Property(e => e.BaseCurrency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.TotalCashHoldings).HasPrecision(18, 2);
        _ = builder.Property(e => e.OpenArExposure).HasPrecision(18, 2);
        _ = builder.Property(e => e.OpenApExposure).HasPrecision(18, 2);
        _ = builder.Property(e => e.NetExposure).HasPrecision(18, 2);
        _ = builder.Property(e => e.LatestSpotRate).HasPrecision(18, 6);
        _ = builder.Property(e => e.Var95Daily).HasPrecision(18, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Currency, e.AsOfDate }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
