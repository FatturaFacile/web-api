// <copyright file="OmniMessagingAccountConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OmniMessagingAccount"/> to "omni_messaging_accounts".</summary>
public sealed class OmniMessagingAccountConfiguration : IEntityTypeConfiguration<OmniMessagingAccount>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OmniMessagingAccount> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("omni_messaging_accounts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ChannelType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.DisplayName).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.WabaPhoneNumberId).HasMaxLength(60);
        _ = builder.Property(e => e.WabaBusinessAccountId).HasMaxLength(60);
        _ = builder.Property(e => e.TelegramBotUsername).HasMaxLength(120);
        _ = builder.Property(e => e.AlphanumericSenderId).HasMaxLength(11);
        _ = builder.Property(e => e.AgcomAliasRegistrationCode).HasMaxLength(60);
        _ = builder.Property(e => e.ProtectedCredentials);
        _ = builder.Property(e => e.ProtectedWebhookSecret);
        _ = builder.Property(e => e.OptOutKeywords);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ChannelType, e.IsActive });
    }
}
