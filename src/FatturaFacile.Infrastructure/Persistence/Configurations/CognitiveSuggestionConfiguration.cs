// <copyright file="CognitiveSuggestionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CognitiveSuggestion"/> to the Laravel table "ai_suggestions". The JSON columns are stored as text, so the same
/// table works on SQLite and PostgreSQL.
/// </summary>
public sealed class CognitiveSuggestionConfiguration : IEntityTypeConfiguration<CognitiveSuggestion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CognitiveSuggestion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ai_suggestions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Ignore(e => e.IsOpen);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Kind).HasMaxLength(SuggestionKinds.MaxLength).IsRequired();
        _ = builder.Property(e => e.Workflow).HasMaxLength(SuggestionKinds.WorkflowMaxLength).IsRequired();
        _ = builder.Property(e => e.SourceType).HasMaxLength(CognitiveSuggestion.SourceTypeMaxLength).IsRequired();
        _ = builder.Property(e => e.SourceReference).HasMaxLength(CognitiveSuggestion.SourceReferenceMaxLength);
        _ = builder.Property(e => e.SourceText);
        _ = builder.Property(e => e.ProposedPayloadJson).IsRequired();
        _ = builder.Property(e => e.FieldConfidencesJson);
        _ = builder.Property(e => e.Confidence).HasPrecision(4, 2);
        _ = builder.Property(e => e.Amount).HasPrecision(14, 2);
        _ = builder.Property(e => e.Reasoning);
        _ = builder.Property(e => e.CitationsJson);
        _ = builder.Property(e => e.Status).HasMaxLength(SuggestionStatuses.MaxLength).IsRequired();
        _ = builder.Property(e => e.Priority).HasMaxLength(SuggestionPriorities.MaxLength).IsRequired();
        _ = builder.Property(e => e.Fingerprint).HasMaxLength(CognitiveSuggestion.FingerprintLength);
        _ = builder.Property(e => e.ProviderUsed).HasMaxLength(AiProviders.MaxLength);
        _ = builder.Property(e => e.ModelUsed).HasMaxLength(AiProviderConfig.ModelMaxLength);
        _ = builder.Property(e => e.DecidedBy);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.DecisionFeedback);
        _ = builder.Property(e => e.FinalPayloadJson);
        _ = builder.Property(e => e.ResultingEntityType).HasMaxLength(CognitiveSuggestion.EntityTypeMaxLength);
        _ = builder.Property(e => e.ResultingEntityId);
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.Priority }).HasDatabaseName("aisg_queue_index");
        _ = builder.HasIndex(e => new { e.TenantId, e.Kind, e.Status }).HasDatabaseName("aisg_kind_index");
        _ = builder.HasIndex(e => new { e.TenantId, e.Fingerprint }).HasDatabaseName("aisg_fingerprint_index");
    }
}
