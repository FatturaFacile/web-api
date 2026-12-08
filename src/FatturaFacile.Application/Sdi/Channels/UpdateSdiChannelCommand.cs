// <copyright file="UpdateSdiChannelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sdi.Channels;

/// <summary>
/// Chooses the SDI channel of the current tenant and stores its settings. A value left out (or null) keeps the stored one.
/// </summary>
public sealed record UpdateSdiChannelCommand : ICommand<SdiChannelDto>, ITransactionalRequest
{
    /// <summary>Gets the channel.</summary>
    public string? Channel { get; init; }

    /// <summary>Gets the environment of the API provider.</summary>
    public Optional<string?> Environment { get; init; }

    /// <summary>Gets the certified address of the company.</summary>
    public string? PecEmail { get; init; }

    /// <summary>Gets the outgoing server.</summary>
    public string? PecSmtpHost { get; init; }

    /// <summary>Gets the outgoing port.</summary>
    public int? PecSmtpPort { get; init; }

    /// <summary>Gets the incoming server.</summary>
    public string? PecImapHost { get; init; }

    /// <summary>Gets the incoming port.</summary>
    public int? PecImapPort { get; init; }

    /// <summary>Gets the mailbox user.</summary>
    public string? PecUsername { get; init; }

    /// <summary>Gets the mailbox password, in clear.</summary>
    public string? PecPassword { get; init; }

    /// <summary>Gets the dedicated SDI address.</summary>
    public string? PecAddress { get; init; }

    /// <summary>Gets the provider credentials, in clear; only "token", "email", "password" and "api_key" are kept.</summary>
    public IReadOnlyDictionary<string, string?>? Credentials { get; init; }

    /// <summary>Gets the webhook secret; one is generated when none is stored.</summary>
    public string? WebhookSecret { get; init; }

    /// <summary>Gets whether outgoing files are signed.</summary>
    public Optional<bool?> SignOutgoing { get; init; }

    /// <summary>Gets the VAT nature of zero rated lines.</summary>
    public Optional<string?> ZeroRateNature { get; init; }

    /// <summary>Gets whether the recipient address is registered.</summary>
    public Optional<bool?> AdeTelematicAddressRegistered { get; init; }

    /// <summary>Gets the day of the conservation agreement.</summary>
    public DateOnly? AdeConservationAgreementAt { get; init; }
}
