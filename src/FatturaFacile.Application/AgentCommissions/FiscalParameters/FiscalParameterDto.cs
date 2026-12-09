// <copyright file="FiscalParameterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.Application.AgentCommissions.FiscalParameters;

/// <summary>
/// A fiscal parameter: a statutory default or an override of the company.
/// </summary>
/// <param name="Id">The parameter.</param>
/// <param name="Code">The code.</param>
/// <param name="MandateType">The mandate it applies to; any when empty.</param>
/// <param name="Year">The first year it applies to; every year when empty.</param>
/// <param name="Value">The numeric value, as text with six decimals.</param>
/// <param name="Payload">The structured value (the FIRR brackets).</param>
/// <param name="LabelKey">The translation key of the label.</param>
/// <param name="IsOverride">Whether the parameter belongs to the company rather than being a statutory default.</param>
public sealed record FiscalParameterDto(
    Guid Id,
    string Code,
    string? MandateType,
    int? Year,
    string? Value,
    JsonElement? Payload,
    string? LabelKey,
    bool IsOverride)
{
    /// <summary>The number of decimals of a value.</summary>
    public const int ValueScale = 6;

    /// <summary>Builds the answer for a parameter.</summary>
    /// <param name="parameter">The parameter.</param>
    /// <returns>The answer.</returns>
    public static FiscalParameterDto From(FiscalParameter parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);
        return new FiscalParameterDto(
            parameter.Id,
            parameter.Code,
            parameter.MandateType,
            parameter.Year,
            DecimalText.FormatOrNull(parameter.Value, ValueScale),
            parameter.Payload,
            parameter.LabelKey,
            parameter.IsOverride);
    }
}
