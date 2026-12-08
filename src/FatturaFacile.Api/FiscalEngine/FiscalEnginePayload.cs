// <copyright file="FiscalEnginePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.FiscalEngine.Rules;
using FatturaFacile.Application.FiscalEngine.Xml;
using FluentValidation;

namespace FatturaFacile.Api.FiscalEngine;

/// <summary>
/// Reads the JSON bodies of the fiscal engine, reporting values of the wrong type with the validation errors.
/// </summary>
public static class FiscalEnginePayload
{
    /// <summary>Reads the preflight request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreflightXmlQuery> PreflightAsync(JsonElement body, IValidator<PreflightXmlQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreflightXmlQuery(reader.ReadString(body, "xml").Value, reader.ReadString(body, "schema").Value);
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads a new rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateFiscalRuleCommand> CreateRuleAsync(JsonElement body, IValidator<CreateFiscalRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateFiscalRuleCommand
        {
            Country = reader.ReadString(body, "country"),
            RuleType = reader.ReadString(body, "rule_type"),
            Code = reader.ReadString(body, "code"),
            ValueDecimal = reader.ReadDecimal(body, "value_decimal"),
            Value = reader.ReadStructure(body, "value"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            LegalReference = reader.ReadString(body, "legal_reference"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the changes of a rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateFiscalRuleCommand> UpdateRuleAsync(Guid id, JsonElement body, IValidator<UpdateFiscalRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateFiscalRuleCommand
        {
            Id = id,
            ValueDecimal = reader.ReadDecimal(body, "value_decimal"),
            Value = reader.ReadStructure(body, "value"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            LegalReference = reader.ReadString(body, "legal_reference"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
