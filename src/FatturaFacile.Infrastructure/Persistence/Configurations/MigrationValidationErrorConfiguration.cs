// <copyright file="MigrationValidationErrorConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DataMigration;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MigrationValidationError"/>.</summary>
public sealed class MigrationValidationErrorConfiguration : IEntityTypeConfiguration<MigrationValidationError>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MigrationValidationError> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("data_migration_validation_errors");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EntityType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SourceRecordIdentifier).HasMaxLength(200);
        _ = builder.Property(e => e.FieldName).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.RawValue).HasMaxLength(500);
        _ = builder.Property(e => e.ErrorCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.SuggestedFix).HasMaxLength(200);
        _ = builder.HasIndex(e => new { e.MigrationJobId, e.RowIndex });
        _ = builder.HasOne<MigrationJob>().WithMany().HasForeignKey(e => e.MigrationJobId).OnDelete(DeleteBehavior.Cascade);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
