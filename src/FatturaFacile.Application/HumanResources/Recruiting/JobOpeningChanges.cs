// <copyright file="JobOpeningChanges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Applies the sent public salary range to a job opening.</summary>
public static class JobOpeningChanges
{
    /// <summary>Writes the salary range of an opening; a missing or empty range clears it.</summary>
    /// <param name="opening">The opening.</param>
    /// <param name="salary">The JSON object sent, or <see langword="null"/>.</param>
    public static void ApplySalary(JobOpening opening, JsonElement? salary)
    {
        ArgumentNullException.ThrowIfNull(opening);
        var min = Read(salary, "min");
        var max = Read(salary, "max");
        if (min is null && max is null)
        {
            opening.SalaryMin = null;
            opening.SalaryMax = null;
            opening.SalaryCurrency = null;
            return;
        }

        opening.SalaryMin = min;
        opening.SalaryMax = max;
        var currency = salary!.Value.TryGetProperty("currency", out var element) && element.ValueKind == JsonValueKind.String ? element.GetString() : null;
        opening.SalaryCurrency = string.IsNullOrEmpty(currency) ? "EUR" : currency.ToUpperInvariant();
    }

    private static decimal? Read(JsonElement? salary, string name)
    {
        return salary is { ValueKind: JsonValueKind.Object } value && value.TryGetProperty(name, out var element) && JobOpeningNumbers.Read(element) is { } number
            ? Math.Round(number, 2, MidpointRounding.AwayFromZero)
            : null;
    }
}
