// <copyright file="SecurityAuditEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of <see cref="SecurityAuditEntry"/> (table "security_audit_entries").
/// </summary>
public sealed class SecurityAuditEntryConfiguration : IEntityTypeConfiguration<SecurityAuditEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SecurityAuditEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("security_audit_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.EventType).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.Property(e => e.SubjectUserId);
        _ = builder.Property(e => e.ActorUserId);
        _ = builder.Property(e => e.AuthMethod).HasMaxLength(40);
        _ = builder.Property(e => e.MfaMethod).HasMaxLength(40);
        _ = builder.Property(e => e.Reason).HasMaxLength(500);
        _ = builder.Property(e => e.IpAddress).HasMaxLength(64);
        _ = builder.Property(e => e.UserAgent).HasMaxLength(1000);
        _ = builder.Property(e => e.PreviousHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.CurrentHash).HasMaxLength(64).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Sequence });
        _ = builder.HasIndex(e => new { e.TenantId, e.OccurredAt });
        _ = builder.HasIndex(e => e.SubjectUserId);
    }
}
