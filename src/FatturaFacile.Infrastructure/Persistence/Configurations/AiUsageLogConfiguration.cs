// <copyright file="AiUsageLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AiUsageLog"/> to the Laravel table "ai_usage_logs".
/// </summary>
public sealed class AiUsageLogConfiguration : IEntityTypeConfiguration<AiUsageLog>
{
    private const int TaskTypeMaxLength = 40;

    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AiUsageLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ai_usage_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Provider).HasMaxLength(AiProviders.MaxLength).IsRequired();
        _ = builder.Property(e => e.Model).HasMaxLength(AiProviderConfig.ModelMaxLength);
        _ = builder.Property(e => e.TaskType).HasMaxLength(TaskTypeMaxLength).IsRequired();
        _ = builder.Property(e => e.DataClassification).HasMaxLength(DataClassifications.MaxLength).IsRequired();
        _ = builder.Property(e => e.PromptTokens);
        _ = builder.Property(e => e.CompletionTokens);
        _ = builder.Property(e => e.TotalTokens);
        _ = builder.Property(e => e.CostUsd).HasPrecision(12, 6);
        _ = builder.Property(e => e.LatencyMs);
        _ = builder.Property(e => e.CacheHit);
        _ = builder.Property(e => e.PiiMasked);
        _ = builder.Property(e => e.Status).HasMaxLength(SuggestionStatuses.MaxLength).IsRequired();
        _ = builder.Property(e => e.Error);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CreatedAt }).HasDatabaseName("aiul_tenant_time_index");
        _ = builder.HasIndex(e => new { e.TenantId, e.Provider, e.CreatedAt }).HasDatabaseName("aiul_provider_time_index");
    }
}
