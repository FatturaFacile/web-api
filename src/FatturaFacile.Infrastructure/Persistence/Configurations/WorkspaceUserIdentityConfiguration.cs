// <copyright file="WorkspaceUserIdentityConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WorkspaceUserIdentity"/> to "collaboration_user_identities".</summary>
public sealed class WorkspaceUserIdentityConfiguration : IEntityTypeConfiguration<WorkspaceUserIdentity>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkspaceUserIdentity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("collaboration_user_identities");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.PlatformType).HasMaxLength(WorkspacePlatforms.MaxLength).IsRequired();
        _ = builder.Property(e => e.ExternalUserId).HasMaxLength(WorkspaceUserIdentity.ExternalUserIdMaxLength).IsRequired();
        _ = builder.Property(e => e.ExternalEmail).HasMaxLength(WorkspaceUserIdentity.EmailMaxLength);
        _ = builder.Property(e => e.ProtectedTokens).HasColumnName("encrypted_oauth_tokens_json");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.PlatformType }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.PlatformType, e.ExternalUserId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
