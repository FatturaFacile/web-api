// <copyright file="OmniProbeAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>What a provider check needs to know about an account.</summary>
/// <param name="ChannelType">The channel type.</param>
/// <param name="Credentials">The credentials in clear.</param>
/// <param name="WabaPhoneNumberId">The WhatsApp phone number identifier.</param>
public sealed record OmniProbeAccount(string ChannelType, IReadOnlyDictionary<string, string> Credentials, string? WabaPhoneNumberId)
{
    /// <summary>Describes the account without its secrets.</summary>
    /// <returns>The description.</returns>
    public override string ToString() => ChannelType;
}
