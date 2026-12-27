// <copyright file="OmniSendRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>A free-form text to send.</summary>
/// <param name="Account">The account and its credentials.</param>
/// <param name="Recipient">The E.164 number, or the Telegram chat.</param>
/// <param name="Body">The text.</param>
public sealed record OmniSendRequest(OmniProbeAccount Account, string Recipient, string Body)
{
    /// <summary>Gets the SMS sender.</summary>
    public string? Sender { get; init; }

    /// <summary>Gets the address of the SMS delivery reports.</summary>
    public Uri? StatusCallbackUrl { get; init; }

    /// <summary>Keeps the recipient, the text and the secrets out of logs.</summary>
    /// <returns>The channel type.</returns>
    public override string ToString() => Account.ChannelType;
}
