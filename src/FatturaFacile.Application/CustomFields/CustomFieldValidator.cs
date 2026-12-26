// <copyright file="CustomFieldValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.CustomFields;

/// <summary>A validator whose messages come from the CUSTOM_FIELDS texts.</summary>
/// <typeparam name="T">The validated type.</typeparam>
public abstract partial class CustomFieldValidator<T> : AbstractValidator<T>
{
    private readonly CustomFieldTexts _texts;

    /// <summary>Initializes a new instance of the <see cref="CustomFieldValidator{T}"/> class.</summary>
    /// <param name="texts">The texts.</param>
    protected CustomFieldValidator(CustomFieldTexts texts)
    {
        ArgumentNullException.ThrowIfNull(texts);
        _texts = texts;
    }

    [GeneratedRegex(@"^[a-z][a-z0-9_]{0,62}\z", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex KeyPattern { get; }

    /// <summary>Tells whether a value is a snake_case key of at most 63 characters.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    protected static bool IsKey(string value) => KeyPattern.IsMatch(value);

    /// <summary>Gets the rule a required text of bounded length breaks.</summary>
    /// <param name="value">The value.</param>
    /// <param name="max">The longest length.</param>
    /// <returns>The rule, or <see langword="null"/>.</returns>
    protected static string? RequiredText(string? value, int max)
    {
        var tooLong = value?.Length > max ? "max" : null;
        return string.IsNullOrWhiteSpace(value) ? "required" : tooLong;
    }

    /// <summary>Gets the rule an optional integer breaks.</summary>
    /// <param name="given">Whether the field was sent.</param>
    /// <param name="value">The value.</param>
    /// <param name="min">The smallest value.</param>
    /// <param name="max">The largest value.</param>
    /// <param name="rule">The rule a value outside the range breaks.</param>
    /// <returns>The rule, or <see langword="null"/>.</returns>
    protected static string? Range(bool given, int? value, int min, int max, string rule)
    {
        if (!given)
        {
            return null;
        }

        var outside = value < min || value > max ? rule : null;
        return value is null ? "integer" : outside;
    }

    /// <summary>Adds a check of one field.</summary>
    /// <param name="path">The path the error is reported under.</param>
    /// <param name="brokenRule">Answers the broken VAL rule, or <see langword="null"/>.</param>
    protected void Check(string path, Func<T, string?> brokenRule) =>
        _ = RuleFor(x => x).CustomAsync(async (instance, context, cancellationToken) =>
        {
            if (brokenRule(instance) is { } rule)
            {
                context.AddFailure(path, await _texts.ValidationAsync(rule, path, cancellationToken).ConfigureAwait(false));
            }
        });

    /// <summary>Adds a check over a list, each failure with its own path.</summary>
    /// <param name="failures">Answers the paths and the broken VAL rules.</param>
    protected void CheckEach(Func<T, IEnumerable<(string Path, string Rule)>> failures) =>
        _ = RuleFor(x => x).CustomAsync(async (instance, context, cancellationToken) =>
        {
            foreach (var (path, rule) in failures(instance).ToList())
            {
                context.AddFailure(path, await _texts.ValidationAsync(rule, path, cancellationToken).ConfigureAwait(false));
            }
        });
}
