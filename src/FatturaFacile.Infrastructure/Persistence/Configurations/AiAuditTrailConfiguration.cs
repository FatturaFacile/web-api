// <copyright file="AiAuditTrailConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AiAuditTrail"/> to the Laravel table "ai_audit_trails": append-only, one chain per tenant.
/// </summary>
public sealed class AiAuditTrailConfiguration : IEntityTypeConfiguration<AiAuditTrail>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AiAuditTrail> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ai_audit_trails");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.EventType).HasMaxLength(AiAuditTrail.EventTypeMaxLength).IsRequired();
        _ = builder.Property(e => e.ActorUserId);
        _ = builder.Property(e => e.SubjectType).HasMaxLength(AiAuditTrail.SubjectTypeMaxLength);
        _ = builder.Property(e => e.SubjectId).HasMaxLength(AiAuditTrail.SubjectIdMaxLength);
        _ = builder.Property(e => e.Provider).HasMaxLength(AiProviders.MaxLength);
        _ = builder.Property(e => e.Model).HasMaxLength(AiProviderConfig.ModelMaxLength);
        _ = builder.Property(e => e.Confidence).HasPrecision(4, 2);
        _ = builder.Property(e => e.PayloadJson);
        _ = builder.Property(e => e.PreviousHash).HasMaxLength(AiAuditTrail.HashLength);
        _ = builder.Property(e => e.Hash).HasMaxLength(AiAuditTrail.HashLength).IsRequired();
        _ = builder.Property(e => e.CreatedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Sequence }).IsUnique().HasDatabaseName("aiat_chain_unique");
        _ = builder.HasIndex(e => new { e.TenantId, e.EventType, e.CreatedAt }).HasDatabaseName("aiat_event_index");
        _ = builder.HasIndex(e => new { e.TenantId, e.SubjectType, e.SubjectId }).HasDatabaseName("aiat_subject_index");
    }
}
