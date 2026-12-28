// <copyright file="BiCalculatedMeasureConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BiCalculatedMeasure"/>.</summary>
public sealed class BiCalculatedMeasureConfiguration : IEntityTypeConfiguration<BiCalculatedMeasure>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BiCalculatedMeasure> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("bi_calculated_measures");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Dataset).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Key).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Label).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.Formula).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.Unit).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Scale);
        _ = builder.HasIndex(e => new { e.TenantId, e.Dataset, e.Key });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
