// <copyright file="ExtractionBatchConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Beekeeping;

/// <summary>Maps <see cref="ExtractionBatch"/> to the bee_extraction_batches table.</summary>
public sealed class ExtractionBatchConfiguration : IEntityTypeConfiguration<ExtractionBatch>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExtractionBatch> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bee_extraction_batches");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LotCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.BotanicalOrigin).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ExtractedKg).HasPrecision(10, 2);
        _ = builder.Property(e => e.TankCode).HasMaxLength(40);
        _ = builder.Property(e => e.MoisturePct).HasPrecision(4, 1);
        _ = builder.Property(e => e.HmfMgKg).HasPrecision(5, 1);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.LotCode }).IsUnique();
    }
}
