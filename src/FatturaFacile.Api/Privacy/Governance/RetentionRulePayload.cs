// <copyright file="RetentionRulePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Privacy.Governance.Retention;
using FluentValidation;

namespace FatturaFacile.Api.Privacy.Governance;

/// <summary>
/// The fields of a retention rule body.
/// </summary>
public sealed class RetentionRulePayload
{
    private readonly JsonFieldReader _reader;

    private RetentionRulePayload(JsonFieldReader reader, UpdateRetentionRuleCommand command)
    {
        _reader = reader;
        Command = command;
    }

    /// <summary>
    /// Gets the command built from the body.
    /// </summary>
    public UpdateRetentionRuleCommand Command { get; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="id">The rule identifier.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static RetentionRulePayload Parse(JsonElement body, Guid id)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateRetentionRuleCommand
        {
            Id = id,
            RetentionDays = reader.ReadInt(body, "retention_days"),
            ActionOnExpiry = reader.ReadString(body, "action_on_expiry"),
            IsEnabled = reader.ReadBoolean(body, "is_enabled"),
            LegalBasisNote = reader.ReadString(body, "legal_basis_note"),
        };
        return new RetentionRulePayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateRetentionRuleCommand> EnsureTypesAsync(IValidator<UpdateRetentionRuleCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(Command, validator, cancellationToken);
}
