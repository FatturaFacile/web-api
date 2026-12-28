// <copyright file="OmniContactConsent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>What a recipient agreed to on one channel family (table "omni_contact_consents").</summary>
public sealed class OmniContactConsent : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the contact.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the E.164 number, or "tg:" followed by a Telegram chat.</summary>
    public string PhoneE164 { get; set; } = string.Empty;

    /// <summary>Gets or sets the channel family: whatsapp, telegram or sms.</summary>
    public string ChannelType { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether transactional messages are accepted.</summary>
    public bool UtilityOptIn { get; set; }

    /// <summary>Gets or sets a value indicating whether marketing is accepted.</summary>
    public bool MarketingOptIn { get; set; }

    /// <summary>Gets or sets when the recipient opted out.</summary>
    public DateTime? OptedOutAt { get; set; }

    /// <summary>Gets or sets why the recipient opted out.</summary>
    public string? OptOutReason { get; set; }

    /// <summary>Gets or sets where the consent comes from.</summary>
    public string ConsentSource { get; set; } = string.Empty;

    /// <summary>Gets or sets when the consent was recorded.</summary>
    public DateTime RecordedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
