// <copyright file="AiAutomationRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AiAutomationRule"/> to the Laravel table "ai_automation_rules".
/// </summary>
public sealed class AiAutomationRuleConfiguration : IEntityTypeConfiguration<AiAutomationRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AiAutomationRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ai_automation_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Workflow).HasMaxLength(SuggestionKinds.WorkflowMaxLength).IsRequired();
        _ = builder.Property(e => e.IsEnabled);
        _ = builder.Property(e => e.AutoApproveEnabled);
        _ = builder.Property(e => e.AutoApproveMinConfidence).HasPrecision(4, 2);
        _ = builder.Property(e => e.MaxAutoAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.DataClassification).HasMaxLength(DataClassifications.MaxLength).IsRequired();
        _ = builder.Property(e => e.PreferredProvider).HasMaxLength(AiProviders.MaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Workflow }).IsUnique().HasDatabaseName("aiar_tenant_workflow_unique");
    }
}
