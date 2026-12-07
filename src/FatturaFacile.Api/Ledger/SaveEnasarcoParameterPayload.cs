// <copyright file="SaveEnasarcoParameterPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Enasarco;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The body of the saving of ENASARCO parameters (Laravel "EnasarcoController@saveParameter"): "year", "agent_type", "rate_percent",
/// "agent_share_percent", "annual_ceiling", "minimum_contribution" and "source".
/// </summary>
public sealed class SaveEnasarcoParameterPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveEnasarcoParameterCommand _command;

    private SaveEnasarcoParameterPayload(JsonFieldReader reader, SaveEnasarcoParameterCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static SaveEnasarcoParameterPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new SaveEnasarcoParameterCommand
        {
            Year = reader.ReadInt(body, "year").Value,
            AgentType = reader.ReadString(body, "agent_type").Value,
            RatePercent = reader.ReadDecimal(body, "rate_percent").Value,
            AgentSharePercent = reader.ReadDecimal(body, "agent_share_percent").Value,
            AnnualCeiling = reader.ReadDecimal(body, "annual_ceiling").Value,
            MinimumContribution = reader.ReadDecimal(body, "minimum_contribution").Value,
            Source = reader.ReadString(body, "source").Value,
        };
        return new SaveEnasarcoParameterPayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveEnasarcoParameterCommand> ToCommandAsync(IValidator<SaveEnasarcoParameterCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
