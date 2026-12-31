// <copyright file="CommunicationConversationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CommunicationConversation"/> to "comm_conversations".</summary>
public sealed class CommunicationConversationConfiguration : IEntityTypeConfiguration<CommunicationConversation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CommunicationConversation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("comm_conversations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CounterpartyAddress).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.CounterpartyName).HasMaxLength(160);
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.Subject).HasMaxLength(255);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.AssignedTo);
        _ = builder.Property(e => e.AssignedAt);
        _ = builder.Property(e => e.UnreadCount);
        _ = builder.Property(e => e.LastMessageAt);
        _ = builder.Property(e => e.ResolvedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Channel, e.CounterpartyAddress });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.LastMessageAt });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
