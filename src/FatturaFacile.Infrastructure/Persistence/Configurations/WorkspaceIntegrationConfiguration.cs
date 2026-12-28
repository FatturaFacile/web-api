// <copyright file="WorkspaceIntegrationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WorkspaceIntegration"/> to "collaboration_workspace_integrations".</summary>
public sealed class WorkspaceIntegrationConfiguration : IEntityTypeConfiguration<WorkspaceIntegration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkspaceIntegration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("collaboration_workspace_integrations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PlatformType).HasMaxLength(WorkspacePlatforms.MaxLength).IsRequired();
        _ = builder.Property(e => e.ExternalWorkspaceId).HasColumnName("external_tenant_or_workspace_id").HasMaxLength(WorkspaceIntegration.ExternalIdMaxLength).IsRequired();
        _ = builder.Property(e => e.ExternalWorkspaceName).HasMaxLength(WorkspaceIntegration.NameMaxLength);
        _ = builder.Property(e => e.ProtectedTokens).HasColumnName("encrypted_oauth_tokens_json");
        _ = builder.Property(e => e.DefaultAlertsChannelId).HasMaxLength(WorkspaceIntegration.ExternalIdMaxLength);
        _ = builder.Property(e => e.BotUserId).HasMaxLength(WorkspaceIntegration.ExternalIdMaxLength);
        _ = builder.Property(e => e.LastHealthStatus).HasMaxLength(WorkspaceIntegration.HealthStatusMaxLength);
        _ = builder.Property(e => e.LastHealthError).HasMaxLength(WorkspaceIntegration.HealthErrorMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PlatformType }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.PlatformType, e.ExternalWorkspaceId });
    }
}
