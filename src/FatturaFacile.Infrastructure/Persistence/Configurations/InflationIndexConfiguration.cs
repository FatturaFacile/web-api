// <copyright file="InflationIndexConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InflationIndex"/> to the Laravel table "sub_inflation_indices".
/// </summary>
public sealed class InflationIndexConfiguration : IEntityTypeConfiguration<InflationIndex>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InflationIndex> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_inflation_indices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.IndexType).HasMaxLength(20).IsRequired();
        _ = builder.Property(i => i.ReferenceMonth);
        _ = builder.Property(i => i.IndexValue).HasPrecision(18, 4);
        _ = builder.Property(i => i.BasePeriod).HasMaxLength(InflationIndex.BasePeriodMaxLength);
        _ = builder.Property(i => i.Source).HasMaxLength(InflationIndex.SourceMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => new { i.TenantId, i.IndexType, i.ReferenceMonth });
    }
}
