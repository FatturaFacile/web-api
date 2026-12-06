// <copyright file="PrivacyValidationRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance;

/// <summary>
/// Validation rules shared by the privacy commands, with the messages of the Laravel validator.
/// </summary>
public static class PrivacyValidationRules
{
    /// <summary>
    /// Requires a non-blank text of at most <paramref name="max"/> characters.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="field">The request field (snake case).</param>
    /// <param name="max">The maximum length.</param>
    /// <returns>The rule builder options.</returns>
    public static IRuleBuilderOptions<T, string?> RequiredText<T>(this IRuleBuilderInitial<T, string?> rule, string field, int max)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(field);
        return rule.Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage($"The {Label(field)} field is required.")
            .MaximumLength(max)
            .WithMessage($"The {Label(field)} field must not be greater than {Number(max)} characters.")
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Limits an optional text to <paramref name="max"/> characters.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="field">The request field (snake case).</param>
    /// <param name="max">The maximum length.</param>
    /// <returns>The rule builder options.</returns>
    public static IRuleBuilderOptions<T, string?> OptionalText<T>(this IRuleBuilderInitial<T, string?> rule, string field, int max)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(field);
        return rule.MaximumLength(max)
            .WithMessage($"The {Label(field)} field must not be greater than {Number(max)} characters.")
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Requires a value among the allowed ones.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="field">The request field (snake case).</param>
    /// <param name="allowed">The allowed values.</param>
    /// <returns>The rule builder options.</returns>
    public static IRuleBuilderOptions<T, string?> RequiredOneOf<T>(this IRuleBuilderInitial<T, string?> rule, string field, IReadOnlyList<string> allowed)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(allowed);
        return rule.Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage($"The {Label(field)} field is required.")
            .Must(value => allowed.Contains(value, StringComparer.Ordinal))
            .WithMessage($"The selected {Label(field)} is invalid.")
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Accepts a missing value or one among the allowed ones.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="field">The request field (snake case).</param>
    /// <param name="allowed">The allowed values.</param>
    /// <returns>The rule builder options.</returns>
    public static IRuleBuilderOptions<T, string?> OptionalOneOf<T>(this IRuleBuilderInitial<T, string?> rule, string field, IReadOnlyList<string> allowed)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(allowed);
        return rule.Must(value => value is null || allowed.Contains(value, StringComparer.Ordinal))
            .WithMessage($"The selected {Label(field)} is invalid.")
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Requires a number of at least <paramref name="minimum"/> when present.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="field">The request field (snake case).</param>
    /// <param name="minimum">The smallest accepted value.</param>
    /// <returns>The rule builder options.</returns>
    public static IRuleBuilderOptions<T, int?> AtLeast<T>(this IRuleBuilderInitial<T, int?> rule, string field, int minimum)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(field);
        return rule.GreaterThanOrEqualTo(minimum)
            .WithMessage($"The {Label(field)} field must be at least {Number(minimum)}.")
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Requires a number within a range.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="field">The request field (snake case).</param>
    /// <param name="minimum">The smallest accepted value.</param>
    /// <param name="maximum">The largest accepted value.</param>
    /// <returns>The rule builder options.</returns>
    public static IRuleBuilderOptions<T, int?> RequiredBetween<T>(this IRuleBuilderInitial<T, int?> rule, string field, int minimum, int maximum)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(field);
        return rule.Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage($"The {Label(field)} field is required.")
            .GreaterThanOrEqualTo(minimum)
            .WithMessage($"The {Label(field)} field must be at least {Number(minimum)}.")
            .LessThanOrEqualTo(maximum)
            .WithMessage($"The {Label(field)} field must not be greater than {Number(maximum)}.")
            .OverridePropertyName(field);
    }

    /// <summary>
    /// Requires a non-empty list of texts of at most <paramref name="itemMax"/> characters.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="field">The request field (snake case).</param>
    /// <param name="itemMax">The maximum length of an item.</param>
    /// <returns>The rule builder options.</returns>
    public static IRuleBuilderOptionsConditions<T, IReadOnlyList<string>?> RequiredTextList<T>(this IRuleBuilderInitial<T, IReadOnlyList<string>?> rule, string field, int itemMax)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(field);
        return rule.Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage($"The {Label(field)} field is required.")
            .Must(items => items!.Count > 0)
            .WithMessage($"The {Label(field)} field must have at least 1 items.")
            .Custom((items, context) => CheckItems(items, field, itemMax, context));
    }

    /// <summary>
    /// Limits the items of an optional list of texts to <paramref name="itemMax"/> characters.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="field">The request field (snake case).</param>
    /// <param name="itemMax">The maximum length of an item.</param>
    /// <returns>The rule builder options.</returns>
    public static IRuleBuilderOptionsConditions<T, IReadOnlyList<string>?> OptionalTextList<T>(this IRuleBuilderInitial<T, IReadOnlyList<string>?> rule, string field, int itemMax)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(field);
        return rule.Custom((items, context) => CheckItems(items, field, itemMax, context));
    }

    private static void CheckItems<T>(IReadOnlyList<string>? items, string field, int itemMax, ValidationContext<T> context)
    {
        if (items is null)
        {
            return;
        }

        for (var index = 0; index < items.Count; index++)
        {
            if (items[index].Length > itemMax)
            {
                var key = $"{field}.{Number(index)}";
                context.AddFailure(key, $"The {Label(key)} field must not be greater than {Number(itemMax)} characters.");
            }
        }
    }

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static string Label(string field) => field.Replace('_', ' ').Replace('.', ' ');
}
