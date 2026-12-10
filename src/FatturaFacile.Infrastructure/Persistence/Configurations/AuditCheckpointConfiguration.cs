// <copyright file="AuditCheckpointConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AuditCheckpoint"/> to the Laravel table "audit_checkpoints".
/// </summary>
public sealed class AuditCheckpointConfiguration : IEntityTypeConfiguration<AuditCheckpoint>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AuditCheckpoint> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("audit_checkpoints");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.Type).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.PeriodRef).HasMaxLength(40);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.Hash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Signature).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.KeyVersion);
        _ = builder.Property(e => e.CreatedAt);
        _ = builder.Property(e => e.AnchoredAt);
        _ = builder.Property(e => e.AnchorUri).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.Type, e.CreatedAt }).HasDatabaseName("idx_audit_checkpoints_tenant_type");
        _ = builder.HasIndex(e => new { e.TenantId, e.Type, e.PeriodRef }).IsUnique().HasDatabaseName("uq_audit_checkpoints_period");
    }
}
