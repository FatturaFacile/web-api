// <copyright file="PriceListConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PriceList"/> to "price_lists".
/// </summary>
public sealed class PriceListConfiguration : IEntityTypeConfiguration<PriceList>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PriceList> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("price_lists");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.Name).HasMaxLength(PriceList.NameMaxLength).IsRequired();
        _ = builder.Property(l => l.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(l => l.IsDefault);
        _ = builder.Property(l => l.IsActive);
        _ = builder.Property(l => l.ValidFrom);
        _ = builder.Property(l => l.ValidTo);
        _ = builder.Property(l => l.ParentPriceListId);
        _ = builder.Property(l => l.PriceAdjustmentPercent).HasPrecision(7, 3);
        _ = builder.Property(l => l.Code).HasMaxLength(PriceList.CodeMaxLength);
        _ = builder.Property(l => l.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(l => l.RoundingMode).HasMaxLength(20).IsRequired();
        _ = builder.Property(l => l.Priority);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PriceList>().WithMany().HasForeignKey(l => l.ParentPriceListId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(l => new { l.TenantId, l.Name }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(l => new { l.TenantId, l.Code }).IsUnique().HasFilter("deleted_at IS NULL AND code IS NOT NULL");
        _ = builder.HasIndex(l => l.ParentPriceListId);
    }
}
