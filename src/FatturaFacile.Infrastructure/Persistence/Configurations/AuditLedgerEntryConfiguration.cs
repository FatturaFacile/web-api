// <copyright file="AuditLedgerEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AuditLedgerEntry"/> to the Laravel table "enterprise_audit_ledger".
/// </summary>
public sealed class AuditLedgerEntryConfiguration : IEntityTypeConfiguration<AuditLedgerEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AuditLedgerEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("enterprise_audit_ledger");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.EventTimestamp);
        _ = builder.Property(e => e.ModuleCode).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Action).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.ResourceType).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.ResourceId).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.ActorUserId);
        _ = builder.Property(e => e.ActorType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ActorRef).HasMaxLength(80);
        _ = builder.Property(e => e.ImpersonatorRef).HasMaxLength(80);
        _ = builder.Property(e => e.Channel).HasMaxLength(12);
        _ = builder.Property(e => e.RequestId).HasMaxLength(64);
        _ = builder.Property(e => e.Category).HasMaxLength(20);
        _ = builder.Property(e => e.ChangesJson);
        _ = builder.Property(e => e.ContextJson);
        _ = builder.Property(e => e.IpAddress).HasMaxLength(45);
        _ = builder.Property(e => e.UserAgent);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.KeyVersion);
        _ = builder.Property(e => e.HashVersion);
        _ = builder.Property(e => e.PreviousHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.RecordHash).HasMaxLength(64).IsRequired();
        _ = builder.Ignore(e => e.EntryId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Sequence }).IsUnique().HasDatabaseName("uq_audit_ledger_tenant_sequence");
        _ = builder.HasIndex(e => new { e.TenantId, e.ResourceType, e.ResourceId, e.EventTimestamp }).HasDatabaseName("idx_audit_resource");
        _ = builder.HasIndex(e => new { e.TenantId, e.Category, e.EventTimestamp }).HasDatabaseName("idx_audit_ledger_category");
        _ = builder.HasIndex(e => new { e.TenantId, e.ActorRef }).HasDatabaseName("idx_audit_ledger_actor_ref");
    }
}
