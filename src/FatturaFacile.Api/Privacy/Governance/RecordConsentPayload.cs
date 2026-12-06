// <copyright file="RecordConsentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Privacy.Governance.Consents;
using FluentValidation;

namespace FatturaFacile.Api.Privacy.Governance;

/// <summary>
/// The fields of a consent ledger request body.
/// </summary>
public sealed class RecordConsentPayload
{
    private readonly JsonFieldReader _reader;

    private RecordConsentPayload(JsonFieldReader reader, RecordConsentCommand command)
    {
        _reader = reader;
        Command = command;
    }

    /// <summary>
    /// Gets the command built from the body.
    /// </summary>
    public RecordConsentCommand Command { get; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="callerIp">The IP address of the caller, used when the body has none.</param>
    /// <param name="callerUserAgent">The user agent of the caller, used when the body has none.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static RecordConsentPayload Parse(JsonElement body, string? callerIp, string? callerUserAgent)
    {
        var reader = new JsonFieldReader();
        var command = new RecordConsentCommand(
            reader.ReadString(body, "subject_type").Value,
            reader.ReadString(body, "subject_entity_id").Value,
            reader.ReadString(body, "subject_identifier").Value,
            reader.ReadString(body, "purpose_code").Value,
            reader.ReadBoolean(body, "consent_granted").Value,
            reader.ReadString(body, "policy_version").Value,
            reader.ReadString(body, "proof_channel").Value,
            reader.ReadDate(body, "captured_at").Value,
            reader.ReadString(body, "ip_address").Value ?? callerIp,
            reader.ReadString(body, "user_agent").Value ?? callerUserAgent);
        return new RecordConsentPayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RecordConsentCommand> EnsureTypesAsync(IValidator<RecordConsentCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(Command, validator, cancellationToken);
}
