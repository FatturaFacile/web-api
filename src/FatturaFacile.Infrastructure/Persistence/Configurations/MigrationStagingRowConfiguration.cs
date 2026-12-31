// <copyright file="MigrationStagingRowConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DataMigration;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MigrationStagingRow"/>.</summary>
public sealed class MigrationStagingRowConfiguration : IEntityTypeConfiguration<MigrationStagingRow>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MigrationStagingRow> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("data_migration_staging_rows");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EntityType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SourceRecordIdentifier).HasMaxLength(200);
        _ = builder.Property(e => e.RawJson).IsRequired();
        _ = builder.HasIndex(e => new { e.MigrationJobId, e.RowIndex });
        _ = builder.HasOne<MigrationJob>().WithMany().HasForeignKey(e => e.MigrationJobId).OnDelete(DeleteBehavior.Cascade);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
