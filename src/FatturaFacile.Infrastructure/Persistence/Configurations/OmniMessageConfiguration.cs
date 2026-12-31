// <copyright file="OmniMessageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OmniMessage"/> to "omni_message_delivery_logs".</summary>
public sealed class OmniMessageConfiguration : IEntityTypeConfiguration<OmniMessage>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OmniMessage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("omni_message_delivery_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ThreadId);
        _ = builder.Property(e => e.AccountId);
        _ = builder.Property(e => e.TemplateId);
        _ = builder.Property(e => e.ChannelType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ExternalMessageId).HasMaxLength(120);
        _ = builder.Property(e => e.SenderIdentifier).HasMaxLength(120);
        _ = builder.Property(e => e.RecipientIdentifier).HasMaxLength(80);
        _ = builder.Property(e => e.Body).HasColumnName("message_body").IsRequired();
        _ = builder.Property(e => e.AttachmentDocumentType).HasMaxLength(40);
        _ = builder.Property(e => e.AttachmentStoragePath).HasMaxLength(255);
        _ = builder.Property(e => e.PaymentLinkUrl);
        _ = builder.Property(e => e.Category).HasMaxLength(20);
        _ = builder.Property(e => e.InteractivePayloadJson);
        _ = builder.Property(e => e.DeliveryStatus).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.FailureReason).HasMaxLength(1000);
        _ = builder.Property(e => e.IsFallbackAttempt);
        _ = builder.Property(e => e.IsSystem);
        _ = builder.Property(e => e.ParentMessageId);
        _ = builder.Property(e => e.CostCreditsUsed).HasPrecision(10, 4);
        _ = builder.Property(e => e.QueuedAt);
        _ = builder.Property(e => e.SentAt);
        _ = builder.Property(e => e.DeliveredAt);
        _ = builder.Property(e => e.ReadAt);
        _ = builder.Property(e => e.RepliedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<OmniConversationThread>().WithMany().HasForeignKey(e => e.ThreadId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<OmniMessagingAccount>().WithMany().HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<OmniMessageTemplate>().WithMany().HasForeignKey(e => e.TemplateId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<OmniMessage>().WithMany().HasForeignKey(e => e.ParentMessageId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.ThreadId, e.CreatedAt });
        _ = builder.HasIndex(e => new { e.AccountId, e.ExternalMessageId });
        _ = builder.HasIndex(e => new { e.TenantId, e.DeliveryStatus });
    }
}
