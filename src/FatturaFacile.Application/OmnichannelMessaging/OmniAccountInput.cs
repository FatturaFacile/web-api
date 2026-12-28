// <copyright file="OmniAccountInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The members of an account sent by a client. A member that is not sent keeps the stored value.</summary>
public sealed class OmniAccountInput
{
    private readonly HashSet<string> _sent = [with(StringComparer.Ordinal)];

    /// <summary>Gets the channel type; ignored on update.</summary>
    public string? ChannelType { get; init; }

    /// <summary>Gets the name.</summary>
    public string? DisplayName
    {
        get;
        init => field = Mark(value, nameof(DisplayName));
    }

    /// <summary>Gets the WhatsApp phone number identifier.</summary>
    public string? WabaPhoneNumberId
    {
        get;
        init => field = Mark(value, nameof(WabaPhoneNumberId));
    }

    /// <summary>Gets the WhatsApp business account identifier.</summary>
    public string? WabaBusinessAccountId
    {
        get;
        init => field = Mark(value, nameof(WabaBusinessAccountId));
    }

    /// <summary>Gets the Telegram bot user name.</summary>
    public string? TelegramBotUsername
    {
        get;
        init => field = Mark(value, nameof(TelegramBotUsername));
    }

    /// <summary>Gets the SMS alphanumeric sender.</summary>
    public string? AlphanumericSenderId
    {
        get;
        init => field = Mark(value, nameof(AlphanumericSenderId));
    }

    /// <summary>Gets the AGCOM alias registration code.</summary>
    public string? AgcomAliasRegistrationCode
    {
        get;
        init => field = Mark(value, nameof(AgcomAliasRegistrationCode));
    }

    /// <summary>Gets the provider credentials; an empty value keeps the stored secret.</summary>
    public IReadOnlyDictionary<string, string?>? Credentials { get; init; }

    /// <summary>Gets the callback secret; empty keeps the stored one.</summary>
    public string? WebhookSecret { get; init; }

    /// <summary>Gets the WhatsApp verification token; empty keeps the stored one.</summary>
    public string? VerifyToken { get; init; }

    /// <summary>Gets the opt-out keywords.</summary>
    public IReadOnlyList<string?>? OptOutKeywords
    {
        get;
        init => field = Mark(value, nameof(OptOutKeywords));
    }

    /// <summary>Gets the fallback delay.</summary>
    public int? FallbackDelayMinutes { get; init; }

    /// <summary>Gets whether the account is in use.</summary>
    public bool? IsActive { get; init; }

    /// <summary>Gets whether the account is the default of its family.</summary>
    public bool? IsDefaultForChannel { get; init; }

    /// <summary>Whether a clearable member was sent.</summary>
    /// <param name="member">The property name.</param>
    /// <returns>True when sent, even as null.</returns>
    public bool Has(string member) => _sent.Contains(member);

    private T Mark<T>(T value, string member)
    {
        _ = _sent.Add(member);
        return value;
    }
}
