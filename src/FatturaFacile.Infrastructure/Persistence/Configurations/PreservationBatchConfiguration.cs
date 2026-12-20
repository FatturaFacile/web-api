// <copyright file="PreservationBatchConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DigitalPreservation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PreservationBatch"/> to the preservation_batches table.</summary>
public sealed class PreservationBatchConfiguration : IEntityTypeConfiguration<PreservationBatch>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PreservationBatch> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("preservation_batches");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PackageId);
        _ = builder.Property(e => e.BatchNumber).HasMaxLength(40);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(5);
        _ = builder.Property(e => e.DocumentCategory).HasMaxLength(40);
        _ = builder.Property(e => e.PeriodFrom);
        _ = builder.Property(e => e.PeriodTo);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.PdvSha256).HasMaxLength(64);
        _ = builder.Property(e => e.PdaSha256).HasMaxLength(64);
        _ = builder.Property(e => e.MerkleRootSha256).HasMaxLength(64);
        _ = builder.Property(e => e.PreviousBatchSha256).HasMaxLength(64);
        _ = builder.Property(e => e.ExternalConservatorId).HasMaxLength(190);
        _ = builder.Property(e => e.RdvReceipt);
        _ = builder.Property(e => e.SealedAt);
        _ = builder.Property(e => e.SealedBy);
        _ = builder.Property(e => e.DispatchedAt);
        _ = builder.Property(e => e.DispatchedBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.BatchNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => e.PackageId);
    }
}
