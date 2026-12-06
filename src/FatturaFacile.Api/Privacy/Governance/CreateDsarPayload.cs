// <copyright file="CreateDsarPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Privacy.Governance.Dsar;
using FluentValidation;

namespace FatturaFacile.Api.Privacy.Governance;

/// <summary>
/// The fields of a data subject request body.
/// </summary>
public sealed class CreateDsarPayload
{
    private readonly JsonFieldReader _reader;

    private CreateDsarPayload(JsonFieldReader reader, CreateDsarRequestCommand command)
    {
        _reader = reader;
        Command = command;
    }

    /// <summary>
    /// Gets the command built from the body.
    /// </summary>
    public CreateDsarRequestCommand Command { get; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static CreateDsarPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CreateDsarRequestCommand(
            reader.ReadString(body, "subject_type").Value,
            reader.ReadString(body, "subject_entity_id").Value,
            reader.ReadString(body, "subject_email").Value,
            reader.ReadString(body, "subject_full_name").Value,
            reader.ReadString(body, "request_type").Value,
            reader.ReadDate(body, "received_at").Value,
            reader.ReadString(body, "audit_notes").Value);
        return new CreateDsarPayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateDsarRequestCommand> EnsureTypesAsync(IValidator<CreateDsarRequestCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(Command, validator, cancellationToken);
}
