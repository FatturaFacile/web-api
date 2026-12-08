// <copyright file="SdiChannelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Channels;

/// <summary>
/// The SDI channel of a company, without its secrets.
/// </summary>
/// <param name="Channel">The chosen channel.</param>
/// <param name="Environment">The environment of the API provider.</param>
/// <param name="PecEmail">The certified address of the company.</param>
/// <param name="PecSmtpHost">The outgoing server.</param>
/// <param name="PecSmtpPort">The outgoing port.</param>
/// <param name="PecImapHost">The incoming server.</param>
/// <param name="PecImapPort">The incoming port.</param>
/// <param name="PecUsername">The mailbox user.</param>
/// <param name="PecPasswordSet">Whether a mailbox password is stored.</param>
/// <param name="PecAddress">The dedicated SDI address.</param>
/// <param name="PecFirstSentAt">When the first file left through the mailbox.</param>
/// <param name="CredentialsSet">The names of the stored provider credentials.</param>
/// <param name="SignOutgoing">Whether outgoing files are signed.</param>
/// <param name="ZeroRateNature">The VAT nature of zero rated lines.</param>
/// <param name="AdeTelematicAddressRegistered">Whether the recipient address is registered.</param>
/// <param name="AdeConservationAgreementAt">The day of the conservation agreement.</param>
/// <param name="LastPollAt">When the channel was last read.</param>
/// <param name="WebhookPath">The path of the provider webhook, for API providers only.</param>
public sealed record SdiChannelDto(
    string? Channel,
    string Environment,
    string? PecEmail,
    string? PecSmtpHost,
    int? PecSmtpPort,
    string? PecImapHost,
    int? PecImapPort,
    string? PecUsername,
    bool PecPasswordSet,
    string? PecAddress,
    DateTime? PecFirstSentAt,
    IReadOnlyList<string> CredentialsSet,
    bool SignOutgoing,
    string? ZeroRateNature,
    bool AdeTelematicAddressRegistered,
    DateOnly? AdeConservationAgreementAt,
    DateTime? LastPollAt,
    [property: System.Text.Json.Serialization.JsonIgnore] string? WebhookPath)
{
    /// <summary>
    /// Gets the absolute address to register on the provider, set by the host that knows its public address.
    /// </summary>
    public string? WebhookUrl { get; init; }
}
