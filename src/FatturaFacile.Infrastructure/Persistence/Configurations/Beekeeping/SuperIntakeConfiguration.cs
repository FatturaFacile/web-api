// <copyright file="SuperIntakeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Beekeeping;

/// <summary>Maps <see cref="SuperIntake"/> to the bee_super_intakes table.</summary>
public sealed class SuperIntakeConfiguration : IEntityTypeConfiguration<SuperIntake>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SuperIntake> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bee_super_intakes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BotanicalOrigin).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.GrossWeightKg).HasPrecision(10, 2);
        _ = builder.Property(e => e.NetWeightKg).HasPrecision(10, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Apiary>().WithMany().HasForeignKey(e => e.ApiaryId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ExtractionBatch>().WithMany().HasForeignKey(e => e.ExtractionBatchId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.ApiaryId, e.HarvestedOn });
    }
}
