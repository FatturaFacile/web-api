// <copyright file="SdiChannelPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sdi.Channels;
using FluentValidation;

namespace FatturaFacile.Api.Sdi;

/// <summary>
/// The fields of an SDI channel update.
/// </summary>
public sealed class SdiChannelPayload
{
    private readonly JsonFieldReader _reader;

    private SdiChannelPayload(JsonFieldReader reader, UpdateSdiChannelCommand command)
    {
        _reader = reader;
        Command = command;
    }

    /// <summary>
    /// Gets the command read from the body.
    /// </summary>
    public UpdateSdiChannelCommand Command { get; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static SdiChannelPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateSdiChannelCommand
        {
            Channel = reader.ReadString(body, "channel").Value,
            Environment = reader.ReadString(body, "environment"),
            PecEmail = reader.ReadString(body, "pec_email").Value,
            PecSmtpHost = reader.ReadString(body, "pec_smtp_host").Value,
            PecSmtpPort = reader.ReadInt(body, "pec_smtp_port").Value,
            PecImapHost = reader.ReadString(body, "pec_imap_host").Value,
            PecImapPort = reader.ReadInt(body, "pec_imap_port").Value,
            PecUsername = reader.ReadString(body, "pec_username").Value,
            PecPassword = reader.ReadString(body, "pec_password").Value,
            PecAddress = reader.ReadString(body, "pec_address").Value,
            Credentials = reader.ReadStringMap(body, "credentials").Value,
            WebhookSecret = reader.ReadString(body, "webhook_secret").Value,
            SignOutgoing = reader.ReadBoolean(body, "sign_outgoing"),
            ZeroRateNature = reader.ReadString(body, "zero_rate_nature"),
            AdeTelematicAddressRegistered = reader.ReadBoolean(body, "ade_telematic_address_registered"),
            AdeConservationAgreementAt = reader.ReadDateOnly(body, "ade_conservation_agreement_at").Value,
        };
        return new SdiChannelPayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateSdiChannelCommand> EnsureTypesAsync(IValidator<UpdateSdiChannelCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(Command, validator, cancellationToken);
}
