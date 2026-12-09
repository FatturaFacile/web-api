// <copyright file="AiInvocationTelemetryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AiInvocationTelemetry"/> to the Laravel table "ai_invocation_telemetries".
/// </summary>
public sealed class AiInvocationTelemetryConfiguration : IEntityTypeConfiguration<AiInvocationTelemetry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AiInvocationTelemetry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ai_invocation_telemetries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.TaskCapability).HasMaxLength(TaskCapabilities.MaxLength).IsRequired();
        _ = builder.Property(e => e.ProviderUsed).HasMaxLength(OrchestratorProviders.MaxLength).IsRequired();
        _ = builder.Property(e => e.ModelUsed).HasMaxLength(AiInvocationTelemetry.ModelMaxLength).IsRequired();
        _ = builder.Property(e => e.IsFallback);
        _ = builder.Property(e => e.IsCacheHit);
        _ = builder.Property(e => e.InputTokens);
        _ = builder.Property(e => e.OutputTokens);
        _ = builder.Property(e => e.EstimatedCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.Currency).HasMaxLength(BudgetCurrencies.Length).IsRequired();
        _ = builder.Property(e => e.LatencyMs);
        _ = builder.Property(e => e.PiiRedactedCount);
        _ = builder.Property(e => e.Status).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ErrorCode).HasMaxLength(80);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CreatedAt });
    }
}
