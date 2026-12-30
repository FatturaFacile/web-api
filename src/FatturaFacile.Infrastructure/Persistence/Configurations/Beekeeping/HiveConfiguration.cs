// <copyright file="HiveConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Beekeeping;

/// <summary>Maps <see cref="Hive"/> to the bee_hives table.</summary>
public sealed class HiveConfiguration : IEntityTypeConfiguration<Hive>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Hive> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bee_hives");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.QrToken).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.HiveType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Origin).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.QueenMarkingColor).HasMaxLength(10);
        _ = builder.Property(e => e.QueenGeneticLine).HasMaxLength(30);
        _ = builder.Property(e => e.QueenBreeder).HasMaxLength(120);
        _ = builder.Property(e => e.QueenPedigreeRef).HasMaxLength(120);
        _ = builder.Property(e => e.QueenStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Temperament).HasMaxLength(20);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Apiary>().WithMany().HasForeignKey(e => e.ApiaryId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.QrToken).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasIndex(e => new { e.TenantId, e.ApiaryId, e.Status });
    }
}
