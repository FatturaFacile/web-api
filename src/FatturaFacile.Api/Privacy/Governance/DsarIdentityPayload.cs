// <copyright file="DsarIdentityPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Privacy.Governance.Dsar;
using FluentValidation;

namespace FatturaFacile.Api.Privacy.Governance;

/// <summary>
/// The fields of an identity verification body.
/// </summary>
public sealed class DsarIdentityPayload
{
    private readonly JsonFieldReader _reader;

    private DsarIdentityPayload(JsonFieldReader reader, VerifyDsarIdentityCommand command)
    {
        _reader = reader;
        Command = command;
    }

    /// <summary>
    /// Gets the command built from the body.
    /// </summary>
    public VerifyDsarIdentityCommand Command { get; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="id">The request identifier.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static DsarIdentityPayload Parse(JsonElement body, Guid id)
    {
        var reader = new JsonFieldReader();
        var command = new VerifyDsarIdentityCommand(id, reader.ReadString(body, "method").Value);
        return new DsarIdentityPayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<VerifyDsarIdentityCommand> EnsureTypesAsync(IValidator<VerifyDsarIdentityCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(Command, validator, cancellationToken);
}
