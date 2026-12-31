// <copyright file="JarringRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Beekeeping;

/// <summary>Maps <see cref="JarringRun"/> to the bee_jarring_runs table.</summary>
public sealed class JarringRunConfiguration : IEntityTypeConfiguration<JarringRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<JarringRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bee_jarring_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.JarLotCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.NetKg).HasPrecision(10, 2);
        _ = builder.Property(e => e.OriginCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.StockMovementsJson).HasColumnName("stock_movements");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ExtractionBatch>().WithMany().HasForeignKey(e => e.ExtractionBatchId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.JarLotCode }).IsUnique();
    }
}
