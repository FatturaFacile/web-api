// <copyright file="ChildcareSubsidyCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Childcare;

namespace FatturaFacile.Application.Childcare;

/// <summary>
/// Applies the parameters of a verified cantonal subsidy rule: fixed_per_day {amount_per_day}, income_brackets_per_day
/// {input, brackets: [{up_to, amount_per_day}]}, income_brackets_percentage {input, brackets: [{up_to, percentage}]} on the gross
/// fees; any method may carry monthly_cap. The amounts are entered and verified by the kindergarten.
/// </summary>
public static class ChildcareSubsidyCalculator
{
    private const string Cap = "monthly_cap";
    private const string PerDay = "amount_per_day";
    private const string Percentage = "percentage";
    private const string UpTo = "up_to";

    /// <summary>Checks the shape of the parameters of a method.</summary>
    /// <param name="method">The method.</param>
    /// <param name="parameters">The parameters.</param>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">They do not match the method.</exception>
    public static void AssertValidParameters(string method, JsonElement parameters)
    {
        var valid = parameters.ValueKind == JsonValueKind.Object && method switch
        {
            ChildcareSubsidyMethods.FixedPerDay => IsAmount(parameters, PerDay),
            ChildcareSubsidyMethods.IncomeBracketsPerDay => HasBrackets(parameters, PerDay),
            ChildcareSubsidyMethods.IncomeBracketsPercentage => HasBrackets(parameters, Percentage),
            _ => false,
        };
        if (!valid || (parameters.TryGetProperty(Cap, out var cap) && cap.ValueKind != JsonValueKind.Null && !IsAmount(parameters, Cap)))
        {
            throw ChildcareErrors.RuleViolation("childcare.subsidy_parameters", $"The values do not fit {method}.");
        }
    }

    /// <summary>Returns the subsidy of a month, never above the cap or the gross fees.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="inputs">The inputs of the child, such as the taxable income.</param>
    /// <param name="referenceCode">The reference code of the child.</param>
    /// <param name="attendedDays">The days present.</param>
    /// <param name="grossFees">The fees before the subsidy.</param>
    /// <returns>The subsidy, rounded to two decimals.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The rule is not verified or an input is missing.</exception>
    public static decimal Calculate(ChildcareSubsidyRule rule, IReadOnlyDictionary<string, decimal>? inputs, string referenceCode, int attendedDays, decimal grossFees)
    {
        ArgumentNullException.ThrowIfNull(rule);
        if (rule.VerifiedAt is null)
        {
            throw ChildcareErrors.RuleViolation(
                "childcare.subsidy_unverified",
                $"The subsidy rule {rule.Name} is not verified.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = rule.Name });
        }

        using var document = JsonDocument.Parse(rule.ParametersJson);
        var parameters = document.RootElement;
        AssertValidParameters(rule.Method, parameters);
        var amount = rule.Method switch
        {
            ChildcareSubsidyMethods.FixedPerDay => Number(parameters, PerDay) * attendedDays,
            ChildcareSubsidyMethods.IncomeBracketsPerDay => Bracket(parameters, inputs, referenceCode, PerDay) * attendedDays,
            _ => grossFees * Bracket(parameters, inputs, referenceCode, Percentage) / 100m,
        };
        if (parameters.TryGetProperty(Cap, out var cap) && cap.ValueKind != JsonValueKind.Null)
        {
            amount = Math.Min(amount, Number(parameters, Cap));
        }

        return decimal.Round(Math.Min(amount, grossFees), 2, MidpointRounding.AwayFromZero);
    }

    private static decimal Bracket(JsonElement parameters, IReadOnlyDictionary<string, decimal>? inputs, string referenceCode, string value)
    {
        var name = parameters.GetProperty("input").GetString()!;
        if (inputs is null || !inputs.TryGetValue(name, out var input))
        {
            throw ChildcareErrors.RuleViolation(
                "childcare.subsidy_input_missing",
                $"The child {referenceCode} has no value for {name}.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = referenceCode, ["input"] = name });
        }

        List<(decimal Limit, decimal Value)> brackets = [];
        var list = parameters.GetProperty("brackets");
        for (var index = 0; index < list.GetArrayLength(); index++)
        {
            brackets.Add((Limit(list[index]), Number(list[index], value)));
        }

        return brackets.OrderBy(b => b.Limit).FirstOrDefault(b => input <= b.Limit).Value;
    }

    private static decimal Limit(JsonElement bracket) => IsOpen(bracket) ? decimal.MaxValue : Number(bracket, UpTo);

    private static bool IsOpen(JsonElement bracket) => !bracket.TryGetProperty(UpTo, out var limit) || limit.ValueKind == JsonValueKind.Null;

    private static bool IsBracket(JsonElement bracket, string value) =>
        bracket.ValueKind == JsonValueKind.Object && (IsOpen(bracket) || IsAmount(bracket, UpTo)) && IsAmount(bracket, value);

    private static bool HasBrackets(JsonElement parameters, string value)
    {
        var named = parameters.TryGetProperty("input", out var input) && input.ValueKind == JsonValueKind.String;
        if (!named || !parameters.TryGetProperty("brackets", out var brackets) || brackets.ValueKind != JsonValueKind.Array)
        {
            return false;
        }

        var valid = brackets.GetArrayLength() > 0;
        for (var index = 0; index < brackets.GetArrayLength(); index++)
        {
            valid &= IsBracket(brackets[index], value);
        }

        return valid;
    }

    private static bool IsAmount(JsonElement element, string name) => Read(element, name) is >= 0;

    private static decimal Number(JsonElement element, string name) => Read(element, name) ?? 0m;

    private static decimal? Read(JsonElement element, string name)
    {
        if (!element.TryGetProperty(name, out var value))
        {
            return null;
        }

        if (value.ValueKind == JsonValueKind.Number)
        {
            return value.TryGetDecimal(out var number) ? number : null;
        }

        var text = value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }
}
