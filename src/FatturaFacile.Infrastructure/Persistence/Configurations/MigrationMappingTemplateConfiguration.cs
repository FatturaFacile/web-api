// <copyright file="MigrationMappingTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DataMigration;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MigrationMappingTemplate"/>.</summary>
public sealed class MigrationMappingTemplateConfiguration : IEntityTypeConfiguration<MigrationMappingTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MigrationMappingTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("data_migration_mapping_templates");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.SourceSystem).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.EntityType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ColumnMappingsJson).IsRequired();
        _ = builder.Property(e => e.TransformationsJson).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.SourceSystem, e.EntityType });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
