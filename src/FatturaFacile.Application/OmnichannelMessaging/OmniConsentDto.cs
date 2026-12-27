// <copyright file="OmniConsentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>A consent of the register.</summary>
public sealed record OmniConsentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the contact.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the number.</summary>
    public string PhoneE164 { get; init; } = string.Empty;

    /// <summary>Gets the channel family.</summary>
    public string ChannelType { get; init; } = string.Empty;

    /// <summary>Gets or initializes a value indicating whether the transactional consent was given.</summary>
    public bool UtilityOptIn { get; init; }

    /// <summary>Gets or initializes a value indicating whether the marketing consent was given.</summary>
    public bool MarketingOptIn { get; init; }

    /// <summary>Gets when the recipient opted out.</summary>
    public DateTime? OptedOutAt { get; init; }

    /// <summary>Gets why.</summary>
    public string? OptOutReason { get; init; }

    /// <summary>Gets where the consent comes from.</summary>
    public string ConsentSource { get; init; } = string.Empty;

    /// <summary>Gets when it was recorded.</summary>
    public DateTime RecordedAt { get; init; }
}
