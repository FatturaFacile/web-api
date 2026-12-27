// <copyright file="OmniConsentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>An opt-in sent by a client.</summary>
public sealed class OmniConsentInput
{
    /// <summary>Gets the number.</summary>
    public string? PhoneE164 { get; init; }

    /// <summary>Gets the channel family: whatsapp, telegram or sms.</summary>
    public string? ChannelType { get; init; }

    /// <summary>Gets the contact.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the transactional consent.</summary>
    public bool? UtilityOptIn { get; init; }

    /// <summary>Gets the marketing consent.</summary>
    public bool? MarketingOptIn { get; init; }

    /// <summary>Gets where the consent comes from.</summary>
    public string? ConsentSource { get; init; }
}
