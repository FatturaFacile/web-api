// <copyright file="BulkOperationSnapshotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BulkOperationSnapshot"/>.</summary>
public sealed class BulkOperationSnapshotConfiguration : IEntityTypeConfiguration<BulkOperationSnapshot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BulkOperationSnapshot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("bulk_operation_snapshots");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EntityType).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.BeforeJson);
        _ = builder.Property(e => e.AfterJson);
        _ = builder.HasIndex(e => new { e.BulkOperationId, e.Sequence });
        _ = builder.HasOne<BulkOperation>().WithMany().HasForeignKey(e => e.BulkOperationId).OnDelete(DeleteBehavior.Cascade);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
