// <copyright file="AiTokenLedgerConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AiTokenLedger"/> to the Laravel table "ai_token_ledgers": append-only.
/// </summary>
public sealed class AiTokenLedgerConfiguration : IEntityTypeConfiguration<AiTokenLedger>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AiTokenLedger> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ai_token_ledgers");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.AuditLogId);
        _ = builder.Property(e => e.FeatureCode).HasMaxLength(FeatureCodes.MaxLength).IsRequired();
        _ = builder.Property(e => e.Provider).HasMaxLength(AiAuditLog.RouteMaxLength).IsRequired();
        _ = builder.Property(e => e.ModelName).HasMaxLength(AiAuditLog.RouteMaxLength).IsRequired();
        _ = builder.Property(e => e.RegionCode).HasMaxLength(AiAuditLog.RouteMaxLength).IsRequired();
        _ = builder.Property(e => e.InputTokens);
        _ = builder.Property(e => e.OutputTokens);
        _ = builder.Property(e => e.TotalTokens);
        _ = builder.Property(e => e.UnitInputCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.UnitOutputCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.EstimatedCost).HasPrecision(18, 6);
        _ = builder.Property(e => e.Currency).HasMaxLength(AiTokenBudget.CurrencyLength).IsRequired();
        _ = builder.Property(e => e.BillingPeriod).HasMaxLength(7).IsRequired();
        _ = builder.Property(e => e.CreatedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.BillingPeriod }).HasDatabaseName("aitl_period_idx");
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.BillingPeriod }).HasDatabaseName("aitl_user_period_idx");
    }
}
