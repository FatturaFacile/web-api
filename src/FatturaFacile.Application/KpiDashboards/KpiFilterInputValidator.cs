// <copyright file="KpiFilterInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Validates the global filter bar.</summary>
public sealed class KpiFilterInputValidator : AbstractValidator<KpiFilterInput>
{
    private const int MaxCompanies = 50;
    private const int MaxCostCenters = 100;
    private const int MaxDays = 3660;
    private const int EarliestYear = 1900;
    private const int LatestYear = 2200;

    private static readonly string[] Booleans = ["0", "1", "true", "false"];

    /// <summary>Initializes a new instance of the <see cref="KpiFilterInputValidator"/> class.</summary>
    public KpiFilterInputValidator()
    {
        _ = RuleFor(f => f.Preset).Must(v => IsOneOf(v, KpiVocabulary.Presets)).OverridePropertyName("preset").WithMessage("The selected preset is invalid.");
        _ = RuleFor(f => f.Comparison).Must(v => IsOneOf(v, KpiVocabulary.Comparisons)).OverridePropertyName("comparison").WithMessage("The selected comparison is invalid.");
        _ = RuleFor(f => f.Currency).Must(v => IsOneOf(v, KpiVocabulary.Currencies)).OverridePropertyName("currency").WithMessage("The selected currency is invalid.");
        _ = RuleFor(f => f.Eliminations).Must(v => v is null || Booleans.Contains(v, StringComparer.OrdinalIgnoreCase))
            .OverridePropertyName("include_intercompany_eliminations").WithMessage("The include intercompany eliminations field must be true or false.");
        _ = RuleFor(f => f.From).Must(IsDayOrEmpty).OverridePropertyName("from").WithMessage("The from field must match the format Y-m-d.");
        _ = RuleFor(f => f.To).Must(IsDayOrEmpty).OverridePropertyName("to").WithMessage("The to field must match the format Y-m-d.");
        _ = When(IsCustom, () =>
        {
            _ = RuleFor(f => f.From).NotEmpty().OverridePropertyName("from").WithMessage("The from field is required for a custom period.");
            _ = RuleFor(f => f.To).NotEmpty().OverridePropertyName("to").WithMessage("The to field is required for a custom period.");
        });
        _ = RuleFor(f => f.To).Must((f, _) => IsOrdered(f)).OverridePropertyName("to").WithMessage("The to field must be a date after or equal to from, at most ten years later.");
        _ = RuleFor(f => f.CompanyIds).Must(ids => ids.Count <= MaxCompanies && ids.All(IsUuid))
            .OverridePropertyName("company_ids").WithMessage("The company ids field must hold at most 50 identifiers.");
        _ = RuleFor(f => f.CostCenterIds).Must(ids => ids.Count <= MaxCostCenters && ids.All(IsUuid))
            .OverridePropertyName("cost_center_ids").WithMessage("The cost center ids field must hold at most 100 identifiers.");
    }

    /// <summary>Reads a day.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The day, or <see langword="null"/>.</returns>
    internal static DateOnly? Day(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    /// <summary>Tells whether the period comes from the two dates.</summary>
    /// <param name="input">The filter.</param>
    /// <returns><see langword="true"/> for a custom period.</returns>
    internal static bool IsCustom(KpiFilterInput input) =>
        string.Equals(input.Preset, "custom", StringComparison.Ordinal) || (input.Preset is null && !string.IsNullOrEmpty(input.From));

    private static bool IsOneOf(string? value, IReadOnlyList<string> allowed) => value is null || allowed.Contains(value, StringComparer.Ordinal);

    private static bool IsUuid(string value) => Guid.TryParse(value, out _);

    private static bool IsDayOrEmpty(string? value) => string.IsNullOrEmpty(value) || Day(value) is { Year: >= EarliestYear and <= LatestYear };

    private static bool IsOrdered(KpiFilterInput input) => !IsCustom(input) || IsSpanAllowed(Day(input.From), Day(input.To));

    private static bool IsSpanAllowed(DateOnly? from, DateOnly? to) =>
        from is null || to is null || to.Value.DayNumber - from.Value.DayNumber is >= 0 and <= MaxDays;
}
