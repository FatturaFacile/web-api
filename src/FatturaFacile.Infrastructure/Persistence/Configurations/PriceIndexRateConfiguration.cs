// <copyright file="PriceIndexRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RecurringContracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PriceIndexRate"/> to the Laravel table "price_index_rates": one value per index and month in a company.
/// </summary>
public sealed class PriceIndexRateConfiguration : IEntityTypeConfiguration<PriceIndexRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PriceIndexRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("price_index_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.IndexType).HasMaxLength(32).IsRequired();
        _ = builder.Property(r => r.Period).HasMaxLength(7).IsRequired();
        _ = builder.Property(r => r.IndexValue).HasPrecision(10, 4);
        _ = builder.Property(r => r.PublishedAt);
        _ = builder.Property(r => r.SourceReference).HasMaxLength(PriceIndexRate.SourceReferenceMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.IndexType, r.Period }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(r => new { r.IndexType, r.Period });
    }
}
