// <copyright file="OmniComplianceContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>What a telecom strategy needs to decide whether a message may leave.</summary>
/// <param name="PhoneE164">The number, or null for a chat without one.</param>
/// <param name="ChannelType">The channel type.</param>
/// <param name="IsTransactional">Whether the message is utility or authentication.</param>
/// <param name="UtilityOptIn">The transactional consent.</param>
/// <param name="MarketingOptIn">The marketing consent.</param>
/// <param name="OptedOut">Whether the recipient opted out.</param>
/// <param name="HasRelationship">Whether there is an existing customer relationship.</param>
public sealed record OmniComplianceContext(string? PhoneE164, string ChannelType, bool IsTransactional, bool UtilityOptIn, bool MarketingOptIn, bool OptedOut, bool HasRelationship)
{
    /// <summary>Gets the SMS alphanumeric sender.</summary>
    public string? AlphanumericSenderId { get; init; }

    /// <summary>Gets the AGCOM registration code of the sender.</summary>
    public string? AgcomRegistrationCode { get; init; }

    /// <summary>Gets the certified numeric SMS sender.</summary>
    public string? CertifiedNumericSender { get; init; }
}
