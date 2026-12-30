// <copyright file="BulkOperationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BulkOperation"/>.</summary>
public sealed class BulkOperationConfiguration : IEntityTypeConfiguration<BulkOperation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BulkOperation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("bulk_operations");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Type).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.EntityType).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.FileName).HasMaxLength(255);
        _ = builder.Property(e => e.FilePath).HasMaxLength(400);
        _ = builder.Property(e => e.OutputPath).HasMaxLength(400);
        _ = builder.Property(e => e.MetadataJson).IsRequired();
        _ = builder.Property(e => e.FailureReason).HasMaxLength(1000);
        _ = builder.Property(e => e.Version).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.CreatedAt });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
