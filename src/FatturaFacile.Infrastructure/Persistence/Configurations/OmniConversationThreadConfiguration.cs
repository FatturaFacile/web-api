// <copyright file="OmniConversationThreadConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OmniConversationThread"/> to "omni_conversation_threads".</summary>
public sealed class OmniConversationThreadConfiguration : IEntityTypeConfiguration<OmniConversationThread>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OmniConversationThread> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("omni_conversation_threads");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.AccountId);
        _ = builder.Property(e => e.RecipientPhoneE164).HasMaxLength(20);
        _ = builder.Property(e => e.RecipientTelegramChatId).HasMaxLength(40);
        _ = builder.Property(e => e.LinkedEntityType).HasMaxLength(20);
        _ = builder.Property(e => e.LinkedEntityId);
        _ = builder.Property(e => e.PreferredChannel).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.AssignedUserId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.UnreadCount);
        _ = builder.Property(e => e.LastMessageAt);
        _ = builder.Property(e => e.LastInboundAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.ContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<OmniMessagingAccount>().WithMany().HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.RecipientPhoneE164 });
        _ = builder.HasIndex(e => new { e.TenantId, e.RecipientTelegramChatId });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.LastMessageAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.LinkedEntityType, e.LinkedEntityId });
        _ = builder.HasIndex(e => new { e.TenantId, e.AssignedUserId });
    }
}
