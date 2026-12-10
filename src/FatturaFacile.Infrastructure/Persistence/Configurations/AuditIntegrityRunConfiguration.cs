// <copyright file="AuditIntegrityRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AuditIntegrityRun"/> to the Laravel table "audit_integrity_runs".
/// </summary>
public sealed class AuditIntegrityRunConfiguration : IEntityTypeConfiguration<AuditIntegrityRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AuditIntegrityRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("audit_integrity_runs");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.Trigger).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.Outcome).HasMaxLength(16);
        _ = builder.Property(e => e.BrokenAtSequence);
        _ = builder.Property(e => e.MissingFromSequence);
        _ = builder.Property(e => e.MissingToSequence);
        _ = builder.Property(e => e.VerifiedEntries);
        _ = builder.Property(e => e.LastSequence);
        _ = builder.Property(e => e.RequestedBy);
        _ = builder.Property(e => e.Error);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.FinishedAt);
        _ = builder.Property(e => e.CreatedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status }).HasDatabaseName("idx_audit_runs_tenant_status");
        _ = builder.HasIndex(e => new { e.TenantId, e.CreatedAt }).HasDatabaseName("idx_audit_runs_tenant_created");
    }
}
