// <copyright file="FiscalRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.FiscalEngine;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// A fiscal rule as the API returns it (Laravel "FiscalRuleResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Scope">"global" for a statutory row, "company" for a row of the company.</param>
/// <param name="Country">The country code.</param>
/// <param name="RuleType">The kind of rule.</param>
/// <param name="Code">The code.</param>
/// <param name="ValueDecimal">The numeric value with six decimals.</param>
/// <param name="Value">The structured value.</param>
/// <param name="ValidFrom">The first day.</param>
/// <param name="ValidTo">The last day.</param>
/// <param name="IsActive">Whether the rule is used.</param>
/// <param name="LegalReference">The legal source.</param>
/// <param name="Notes">The notes.</param>
public sealed record FiscalRuleDto(
    Guid Id,
    string Scope,
    string Country,
    string RuleType,
    string Code,
    string? ValueDecimal,
    JsonElement? Value,
    DateOnly ValidFrom,
    DateOnly? ValidTo,
    bool IsActive,
    string? LegalReference,
    string? Notes)
{
    /// <summary>The scope of a statutory row.</summary>
    public const string GlobalScope = "global";

    /// <summary>The scope of a row of the company.</summary>
    public const string CompanyScope = "company";

    /// <summary>Maps a rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The DTO.</returns>
    public static FiscalRuleDto From(FiscalRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        JsonElement? value = null;
        if (rule.ValueJson is { } json)
        {
            using var document = JsonDocument.Parse(json);
            value = document.RootElement.Clone();
        }

        return new FiscalRuleDto(
            rule.Id,
            rule.TenantId is null ? GlobalScope : CompanyScope,
            rule.Country,
            rule.RuleType,
            rule.Code,
            rule.ValueDecimal?.ToString("0.000000", CultureInfo.InvariantCulture),
            value,
            rule.ValidFrom,
            rule.ValidTo,
            rule.IsActive,
            rule.LegalReference,
            rule.Notes);
    }
}
