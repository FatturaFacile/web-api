// <copyright file="EvaluateCustomFieldFormulaQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.CustomFields.Formula;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="EvaluateCustomFieldFormulaQuery"/>.</summary>
public sealed class EvaluateCustomFieldFormulaQueryHandler : IRequestHandler<EvaluateCustomFieldFormulaQuery, CustomFieldFormulaResultDto>
{
    /// <inheritdoc/>
    public Task<CustomFieldFormulaResultDto> Handle(EvaluateCustomFieldFormulaQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var formula = FormulaParser.Parse(request.Expression!);
        var context = Context(request.Context);
        return Task.FromResult(new CustomFieldFormulaResultDto(FormulaValues.Normalize(formula.Compute(context)), formula.Variables));
    }

    private static Dictionary<string, object?> Context(JsonElement? sample) =>
        sample is { ValueKind: JsonValueKind.Object } value ? Map(value) : [with(StringComparer.Ordinal)];

    private static Dictionary<string, object?> Map(JsonElement value)
    {
        var map = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var property in value.Deserialize<Dictionary<string, JsonElement>>()!)
        {
            map[property.Key] = property.Value.ValueKind switch
            {
                JsonValueKind.Object => Map(property.Value),
                JsonValueKind.String => property.Value.GetString(),
                JsonValueKind.Number => property.Value.GetDouble(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Undefined or JsonValueKind.Array or JsonValueKind.Null => null,
                _ => null,
            };
        }

        return map;
    }
}
