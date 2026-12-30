// <copyright file="OmniMessagingAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>A connected channel: a WhatsApp Cloud API number, a Telegram bot or an SMS gateway account (table "omni_messaging_accounts").</summary>
public sealed class OmniMessagingAccount : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the channel type, one of <see cref="OmniChannelTypes"/>.</summary>
    public string ChannelType { get; set; } = string.Empty;

    /// <summary>Gets or sets the name shown to users.</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Gets or sets the WhatsApp phone number identifier.</summary>
    public string? WabaPhoneNumberId { get; set; }

    /// <summary>Gets or sets the WhatsApp business account identifier.</summary>
    public string? WabaBusinessAccountId { get; set; }

    /// <summary>Gets or sets the Telegram bot user name.</summary>
    public string? TelegramBotUsername { get; set; }

    /// <summary>Gets or sets the SMS alphanumeric sender.</summary>
    public string? AlphanumericSenderId { get; set; }

    /// <summary>Gets or sets the AGCOM alias registration code.</summary>
    public string? AgcomAliasRegistrationCode { get; set; }

    /// <summary>Gets or sets the protected provider credentials, never returned to a client.</summary>
    public string? ProtectedCredentials { get; set; }

    /// <summary>Gets or sets the protected secret of the provider callbacks, never returned to a client.</summary>
    public string? ProtectedWebhookSecret { get; set; }

    /// <summary>Gets or sets the opt-out keywords; null uses the defaults.</summary>
    [SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "Mapped by the JSON string list converter.")]
    public List<string>? OptOutKeywords { get; set; }

    /// <summary>Gets or sets the minutes before the SMS fallback.</summary>
    public int FallbackDelayMinutes { get; set; } = 5;

    /// <summary>Gets or sets a value indicating whether the account is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the account is the default of its channel family.</summary>
    public bool IsDefaultForChannel { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
