// <copyright file="GenerateEnasarcoPrincipalStatementsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Enasarco;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The body of the generation of the ENASARCO statements of the principal (Laravel "EnasarcoController@generatePrincipalStatement"):
/// "year", "quarter", "agent_type" and the optional "agent_types".
/// </summary>
public sealed class GenerateEnasarcoPrincipalStatementsPayload
{
    private readonly JsonFieldReader _reader;
    private readonly GenerateEnasarcoPrincipalStatementsCommand _command;

    private GenerateEnasarcoPrincipalStatementsPayload(JsonFieldReader reader, GenerateEnasarcoPrincipalStatementsCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static GenerateEnasarcoPrincipalStatementsPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateEnasarcoPrincipalStatementsCommand
        {
            Year = reader.ReadInt(body, "year").Value,
            Quarter = reader.ReadInt(body, "quarter").Value,
            AgentType = reader.ReadString(body, "agent_type").Value,
            AgentTypes = reader.ReadStringList(body, "agent_types").Value,
        };
        return new GenerateEnasarcoPrincipalStatementsPayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<GenerateEnasarcoPrincipalStatementsCommand> ToCommandAsync(IValidator<GenerateEnasarcoPrincipalStatementsCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
