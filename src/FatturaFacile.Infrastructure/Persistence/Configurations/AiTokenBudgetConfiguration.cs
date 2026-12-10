// <copyright file="AiTokenBudgetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AiTokenBudget"/> to the Laravel table "ai_token_budgets".
/// </summary>
public sealed class AiTokenBudgetConfiguration : IEntityTypeConfiguration<AiTokenBudget>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AiTokenBudget> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ai_token_budgets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.FeatureCode).HasMaxLength(FeatureCodes.MaxLength).IsRequired();
        _ = builder.Property(e => e.PeriodType).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(AiTokenBudget.CurrencyLength).IsRequired();
        _ = builder.Property(e => e.MonthlyTokenLimit);
        _ = builder.Property(e => e.MonthlyCostLimit).HasPrecision(18, 4);
        _ = builder.Property(e => e.AlertThresholdPercent);
        _ = builder.Property(e => e.HardCapEnabled);
        _ = builder.Property(e => e.LastAlertSentAt);
        _ = builder.Ignore(e => e.Level);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId }).HasDatabaseName("aibud_user_idx");
    }
}
