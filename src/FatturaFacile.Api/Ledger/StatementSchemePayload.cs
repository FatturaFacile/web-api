// <copyright file="StatementSchemePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.StatementSchemes;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The fields of a statement scheme request body (Laravel "StoreStatementSchemeRequest").
/// </summary>
public sealed class StatementSchemePayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateStatementSchemeCommand _command;

    private StatementSchemePayload(JsonFieldReader reader, CreateStatementSchemeCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static StatementSchemePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CreateStatementSchemeCommand
        {
            Name = reader.ReadString(body, "name"),
            StatementType = reader.ReadString(body, "statement_type"),
            Description = reader.ReadString(body, "description"),
            Rows = reader.ReadArray(body, "rows").Select((item, index) => ReadRow(reader, item, index)),
        };
        return new StatementSchemePayload(reader, command);
    }

    /// <summary>
    /// Builds the create command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateStatementSchemeCommand> EnsureTypesAsync(IValidator<CreateStatementSchemeCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);

    private static StatementSchemeRowInput ReadRow(JsonFieldReader reader, JsonElement item, int index)
    {
        var prefix = "rows." + index.ToString(CultureInfo.InvariantCulture) + ".";
        var prefixes = reader.ReadArray(item, "account_prefixes", prefix + "account_prefixes");
        var formula = reader.ReadArray(item, "formula", prefix + "formula");
        return new StatementSchemeRowInput(
            reader.ReadString(item, "code", prefix + "code").Value,
            reader.ReadString(item, "label", prefix + "label").Value,
            reader.ReadString(item, "row_type", prefix + "row_type").Value,
            reader.ReadInt(item, "sign", prefix + "sign").Value,
            prefixes.Value is null ? null : [.. prefixes.Value.Select((element, at) => ReadPrefix(reader, element, prefix + "account_prefixes." + at.ToString(CultureInfo.InvariantCulture)))],
            formula.Value is null ? null : [.. formula.Value.Select((element, at) => ReadOperand(reader, element, prefix + "formula." + at.ToString(CultureInfo.InvariantCulture)))]);
    }

    private static string ReadPrefix(JsonFieldReader reader, JsonElement element, string key)
    {
        var wrapper = JsonSerializer.SerializeToElement(new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["value"] = element });
        return reader.ReadString(wrapper, "value", key).Value ?? string.Empty;
    }

    private static StatementFormulaOperandInput ReadOperand(JsonFieldReader reader, JsonElement element, string key) =>
        new(reader.ReadString(element, "row", key + ".row").Value, reader.ReadInt(element, "sign", key + ".sign").Value);
}
