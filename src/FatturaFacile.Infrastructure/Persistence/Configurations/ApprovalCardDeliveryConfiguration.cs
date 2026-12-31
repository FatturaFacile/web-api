// <copyright file="ApprovalCardDeliveryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ApprovalCardDelivery"/> to "interactive_approval_card_deliveries".</summary>
public sealed class ApprovalCardDeliveryConfiguration : IEntityTypeConfiguration<ApprovalCardDelivery>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ApprovalCardDelivery> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("interactive_approval_card_deliveries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ApprovalInstanceId);
        _ = builder.Property(e => e.ApprovalStepId);
        _ = builder.Property(e => e.RecipientUserId);
        _ = builder.Property(e => e.PlatformType).HasMaxLength(WorkspacePlatforms.MaxLength).IsRequired();
        _ = builder.Property(e => e.ExternalChannelId).HasColumnName("external_channel_or_chat_id").HasMaxLength(ApprovalCardDelivery.ExternalIdMaxLength);
        _ = builder.Property(e => e.ExternalMessageId).HasMaxLength(ApprovalCardDelivery.ExternalIdMaxLength);
        _ = builder.Property(e => e.CardState).HasMaxLength(ApprovalCardStates.MaxLength).IsRequired();
        _ = builder.Property(e => e.Locale).HasMaxLength(ApprovalCardDelivery.LocaleMaxLength);
        _ = builder.Property(e => e.ActionedByExternalUserId).HasMaxLength(ApprovalCardDelivery.ExternalIdMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CardState, e.ExpiresAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.ApprovalInstanceId });
        _ = builder.HasIndex(e => new { e.PlatformType, e.ExternalMessageId });
        _ = builder.HasIndex(e => new { e.ApprovalStepId, e.RecipientUserId, e.PlatformType }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
