// <copyright file="AuditExportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AuditExport"/> to the Laravel table "audit_exports".
/// </summary>
public sealed class AuditExportConfiguration : IEntityTypeConfiguration<AuditExport>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AuditExport> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("audit_exports");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.RequestedBy);
        _ = builder.Property(e => e.IdempotencyKey).HasMaxLength(120);
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.FromDate);
        _ = builder.Property(e => e.ToDate);
        _ = builder.Property(e => e.FiltersJson);
        _ = builder.Property(e => e.FromSequence);
        _ = builder.Property(e => e.ToSequence);
        _ = builder.Property(e => e.StartHash).HasMaxLength(64);
        _ = builder.Property(e => e.EndHash).HasMaxLength(64);
        _ = builder.Property(e => e.EntriesCount);
        _ = builder.Property(e => e.VerificationOutcome).HasMaxLength(16);
        _ = builder.Property(e => e.Path).HasMaxLength(500);
        _ = builder.Property(e => e.Sha256).HasMaxLength(64);
        _ = builder.Property(e => e.Signature).HasMaxLength(128);
        _ = builder.Property(e => e.Error);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.CreatedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.CreatedAt }).HasDatabaseName("idx_audit_exports_tenant_created");
        _ = builder.HasIndex(e => new { e.TenantId, e.IdempotencyKey }).IsUnique().HasDatabaseName("uq_audit_exports_idempotency");
    }
}
