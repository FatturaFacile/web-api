// <copyright file="JobOpeningInputRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The field rules of the job opening forms, worded like the Laravel form request.</summary>
public static class JobOpeningInputRules
{
    private const int MaximumOpenings = 1000;
    private const int MaximumTitle = 200;
    private const int MaximumText = 20_000;
    private static readonly string[] Currencies = ["EUR", "CHF"];
    private static readonly string[] TextFields = ["title", "description", "requirements", "benefits"];

    /// <summary>Checks the fields of a job opening.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="input">The fields sent.</param>
    /// <param name="presence">Required when the opening is created, required when sent on a change.</param>
    public static void Check(ICollection<ValidationFailure> failures, JobOpeningInput input, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(input);
        _ = ContractRules.Filled(failures, "position_id", input.PositionId, presence);
        ContractRules.Text(failures, "location_site", input.LocationSite, presence, 150);
        ContractRules.OneOf(failures, "employment_type", input.EmploymentType, presence, RecruitingEmploymentTypes.All);
        ContractRules.WholeNumber(failures, "openings_count", input.OpeningsCount, Presence.Optional, 1);
        if (input.OpeningsCount.Or(fallback: null) is > MaximumOpenings)
        {
            ContractRules.Add(failures, "openings_count", $"The openings count field must not be greater than {MaximumOpenings.ToString(CultureInfo.InvariantCulture)}.");
        }

        Salary(failures, input.SalaryRangePublic);
        Languages(failures, input.PublishedLanguages, presence);
        Translations(failures, input.Translations, presence);
    }

    private static void Salary(ICollection<ValidationFailure> failures, Optional<JsonElement?> value)
    {
        if (value.Or(fallback: null) is not { } salary)
        {
            return;
        }

        if (salary.ValueKind != JsonValueKind.Object)
        {
            ContractRules.Add(failures, "salary_range_public", "The salary range public field must be an array.");
            return;
        }

        var min = Number(failures, salary, "min");
        var max = Number(failures, salary, "max");
        if (min is { } low && max is { } high && high < low)
        {
            ContractRules.Add(failures, "salary_range_public.max", "The maximum salary must be greater than or equal to the minimum salary.");
        }

        if (salary.TryGetProperty("currency", out var currency) && currency.ValueKind != JsonValueKind.Null
            && (currency.ValueKind != JsonValueKind.String || !Currencies.Contains(currency.GetString(), StringComparer.Ordinal)))
        {
            ContractRules.Add(failures, "salary_range_public.currency", "The selected salary range public.currency is invalid.");
        }
    }

    private static decimal? Number(ICollection<ValidationFailure> failures, JsonElement salary, string name)
    {
        if (!salary.TryGetProperty(name, out var element) || element.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        var field = "salary_range_public." + name;
        var number = JobOpeningNumbers.Read(element);
        if (number is null)
        {
            ContractRules.Add(failures, field, $"The salary range public.{name} field must be a number.");
        }
        else if (number < 0)
        {
            ContractRules.Add(failures, field, $"The salary range public.{name} field must be at least 0.");
        }

        return number;
    }

    private static void Languages(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<string>?> value, Presence presence)
    {
        if (value.Or(fallback: null) is not { } languages)
        {
            if (presence == Presence.Required || (presence == Presence.RequiredWhenSent && value.HasValue))
            {
                ContractRules.Add(failures, "published_languages", "The published languages field is required.");
            }

            return;
        }

        if (languages.Count == 0)
        {
            ContractRules.Add(failures, "published_languages", "The published languages field must have at least 1 items.");
        }

        for (var index = 0; index < languages.Count; index++)
        {
            var field = $"published_languages.{index.ToString(CultureInfo.InvariantCulture)}";
            if (!RecruitingLocales.All.Contains(languages[index], StringComparer.Ordinal))
            {
                ContractRules.Add(failures, field, $"The selected {field} is invalid.");
            }
            else if (languages.Take(index).Contains(languages[index], StringComparer.Ordinal))
            {
                ContractRules.Add(failures, field, $"The {field} field has a duplicate value.");
            }
        }
    }

    private static void Translations(ICollection<ValidationFailure> failures, Optional<JsonElement?> value, Presence presence)
    {
        if (value.Or(fallback: null) is not { } translations)
        {
            if (presence == Presence.Required || (presence == Presence.RequiredWhenSent && value.HasValue))
            {
                ContractRules.Add(failures, "translations", "The translations field is required.");
            }

            return;
        }

        if (translations.ValueKind == JsonValueKind.Array && translations.GetArrayLength() == 0)
        {
            return;
        }

        if (translations.ValueKind != JsonValueKind.Object)
        {
            ContractRules.Add(failures, "translations", "The translations field must be an array.");
            return;
        }

        foreach (var (locale, text) in translations.Deserialize<Dictionary<string, JsonElement>>()?.AsEnumerable() ?? [])
        {
            Translation(failures, locale, text);
        }
    }

    private static void Translation(ICollection<ValidationFailure> failures, string locale, JsonElement value)
    {
        var prefix = "translations." + locale;
        if (value.ValueKind != JsonValueKind.Object)
        {
            ContractRules.Add(failures, prefix, $"The {prefix} field must be an array.");
            return;
        }

        foreach (var name in TextFields)
        {
            if (!value.TryGetProperty(name, out var text) || text.ValueKind == JsonValueKind.Null)
            {
                continue;
            }

            var field = $"{prefix}.{name}";
            var limit = string.Equals(name, "title", StringComparison.Ordinal) ? MaximumTitle : MaximumText;
            if (text.ValueKind != JsonValueKind.String)
            {
                ContractRules.Add(failures, field, $"The {field} field must be a string.");
            }
            else if (text.GetString()!.Length > limit)
            {
                ContractRules.Add(failures, field, $"The {field} field must not be greater than {limit.ToString(CultureInfo.InvariantCulture)} characters.");
            }
        }
    }
}
