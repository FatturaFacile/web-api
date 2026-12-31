// <copyright file="MigrationJobConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DataMigration;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MigrationJob"/>.</summary>
public sealed class MigrationJobConfiguration : IEntityTypeConfiguration<MigrationJob>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MigrationJob> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("data_migration_jobs");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.SourceSystem).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.TargetEntitiesJson).HasMaxLength(400).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.MetadataJson).IsRequired();
        _ = builder.Property(e => e.Version).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.CreatedAt });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
