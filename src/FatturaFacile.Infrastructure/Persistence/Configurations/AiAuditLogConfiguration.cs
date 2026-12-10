// <copyright file="AiAuditLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AiAuditLog"/> to the Laravel table "ai_audit_logs": append-only, one hash chain per tenant.
/// </summary>
public sealed class AiAuditLogConfiguration : IEntityTypeConfiguration<AiAuditLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AiAuditLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ai_audit_logs");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ChainSequence);
        _ = builder.Property(e => e.PreviousHash).HasMaxLength(AuditHashChain.HashLength).IsRequired();
        _ = builder.Property(e => e.PayloadHash).HasMaxLength(AuditHashChain.HashLength).IsRequired();
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.CorrelationId).HasMaxLength(AiAuditLog.CorrelationMaxLength).IsRequired();
        _ = builder.Property(e => e.FeatureCode).HasMaxLength(FeatureCodes.MaxLength).IsRequired();
        _ = builder.Property(e => e.DataSensitivityClass).HasMaxLength(DataSensitivityClasses.MaxLength).IsRequired();
        _ = builder.Property(e => e.ActionCategory).HasMaxLength(ActionCategories.MaxLength).IsRequired();
        _ = builder.Property(e => e.ProviderUsed).HasMaxLength(AiAuditLog.RouteMaxLength);
        _ = builder.Property(e => e.ModelUsed).HasMaxLength(AiAuditLog.RouteMaxLength);
        _ = builder.Property(e => e.RegionCode).HasMaxLength(AiAuditLog.RouteMaxLength);
        _ = builder.Property(e => e.IsSovereignRoute);
        _ = builder.Property(e => e.PiiEntitiesDetectedCount);
        _ = builder.Property(e => e.PiiEntityTypesSummaryJson);
        _ = builder.Property(e => e.PromptSanitizedPreview);
        _ = builder.Property(e => e.ResponseSanitizedPreview);
        _ = builder.Property(e => e.Status).HasMaxLength(AuditStatuses.MaxLength).IsRequired();
        _ = builder.Property(e => e.RequiresHitl);
        _ = builder.Property(e => e.HitlStatus).HasMaxLength(HitlStatuses.MaxLength).IsRequired();
        _ = builder.Property(e => e.HitlReviewedBy);
        _ = builder.Property(e => e.HitlReviewedAt);
        _ = builder.Property(e => e.HitlNotes);
        _ = builder.Property(e => e.LatencyMs);
        _ = builder.Property(e => e.CreatedAt);
        _ = builder.Property(e => e.UpdatedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ChainSequence }).IsUnique().HasDatabaseName("aial_chain_unique");
        _ = builder.HasIndex(e => new { e.TenantId, e.HitlStatus }).HasDatabaseName("aial_hitl_index");
        _ = builder.HasIndex(e => new { e.TenantId, e.CreatedAt }).HasDatabaseName("aial_created_index");
    }
}
