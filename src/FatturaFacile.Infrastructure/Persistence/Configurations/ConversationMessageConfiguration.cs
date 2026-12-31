// <copyright file="ConversationMessageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ConversationMessage"/> to "comm_conversation_messages".</summary>
public sealed class ConversationMessageConfiguration : IEntityTypeConfiguration<ConversationMessage>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConversationMessage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("comm_conversation_messages");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ConversationId);
        _ = builder.Property(e => e.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SenderAddress).HasMaxLength(190);
        _ = builder.Property(e => e.SenderUserId);
        _ = builder.Property(e => e.Body).IsRequired();
        _ = builder.Property(e => e.DeliveryLogId);
        _ = builder.Property(e => e.DeliveryStatus).HasMaxLength(20);
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.HasIndex(e => new { e.ConversationId, e.OccurredAt });
        _ = builder.HasOne<CommunicationConversation>().WithMany().HasForeignKey(e => e.ConversationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
