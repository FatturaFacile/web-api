// <copyright file="PreferenceRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Settings.Preferences;

/// <summary>
/// Builders of <see cref="PreferenceRule"/> values.
/// </summary>
public static class PreferenceRules
{
    /// <summary>
    /// Creates a text rule.
    /// </summary>
    /// <param name="maxLength">The maximum length.</param>
    /// <param name="required">Whether the option is required.</param>
    /// <returns>The rule.</returns>
    public static PreferenceRule Text(int? maxLength = null, bool required = false) =>
        new() { Kind = PreferenceKind.Text, MaxLength = maxLength, Required = required };

    /// <summary>
    /// Creates a text rule limited to a set of values.
    /// </summary>
    /// <param name="allowed">The accepted values.</param>
    /// <param name="required">Whether the option is required.</param>
    /// <returns>The rule.</returns>
    public static PreferenceRule OneOf(IReadOnlyList<string> allowed, bool required = false) =>
        new() { Kind = PreferenceKind.Text, Allowed = allowed, Required = required };

    /// <summary>
    /// Creates a text rule that must match a pattern.
    /// </summary>
    /// <param name="pattern">The pattern.</param>
    /// <returns>The rule.</returns>
    public static PreferenceRule Matching(Regex pattern) => new() { Kind = PreferenceKind.Text, Pattern = pattern };

    /// <summary>
    /// Creates an e-mail rule.
    /// </summary>
    /// <param name="maxLength">The maximum length.</param>
    /// <returns>The rule.</returns>
    public static PreferenceRule Email(int maxLength) => new() { Kind = PreferenceKind.Text, IsEmail = true, MaxLength = maxLength };

    /// <summary>
    /// Creates a time zone rule.
    /// </summary>
    /// <returns>The rule.</returns>
    public static PreferenceRule Timezone() => new() { Kind = PreferenceKind.Text, IsTimezone = true };

    /// <summary>
    /// Creates a UUID rule.
    /// </summary>
    /// <returns>The rule.</returns>
    public static PreferenceRule Uuid() => new() { Kind = PreferenceKind.Text, IsUuid = true };

    /// <summary>
    /// Creates a whole number rule.
    /// </summary>
    /// <param name="minimum">The lowest value.</param>
    /// <param name="maximum">The highest value.</param>
    /// <param name="required">Whether the option is required.</param>
    /// <returns>The rule.</returns>
    public static PreferenceRule Whole(int minimum, int maximum, bool required = false) =>
        new() { Kind = PreferenceKind.WholeNumber, Minimum = minimum, Maximum = maximum, Required = required };

    /// <summary>
    /// Creates a decimal number rule.
    /// </summary>
    /// <param name="minimum">The lowest value.</param>
    /// <param name="maximum">The highest value.</param>
    /// <param name="required">Whether the option is required.</param>
    /// <returns>The rule.</returns>
    public static PreferenceRule Number(decimal minimum, decimal maximum, bool required = false) =>
        new() { Kind = PreferenceKind.Number, Minimum = minimum, Maximum = maximum, Required = required };

    /// <summary>
    /// Creates a boolean rule.
    /// </summary>
    /// <returns>The rule.</returns>
    public static PreferenceRule Boolean() => new() { Kind = PreferenceKind.Boolean };

    /// <summary>
    /// Creates an object rule.
    /// </summary>
    /// <param name="children">The options of the object.</param>
    /// <returns>The rule.</returns>
    public static PreferenceRule Section(IReadOnlyDictionary<string, PreferenceRule> children) =>
        new() { Kind = PreferenceKind.Section, Children = children };

    /// <summary>
    /// Creates a list rule.
    /// </summary>
    /// <param name="item">The rule of the items.</param>
    /// <param name="maxItems">The maximum number of items.</param>
    /// <returns>The rule.</returns>
    public static PreferenceRule ListOf(PreferenceRule item, int maxItems) =>
        new() { Kind = PreferenceKind.List, Item = item, MaxLength = maxItems };

    /// <summary>
    /// Creates a map rule.
    /// </summary>
    /// <param name="value">The rule of the values.</param>
    /// <param name="keyError">The check of the keys.</param>
    /// <returns>The rule.</returns>
    public static PreferenceRule MapOf(PreferenceRule value, Func<string, string?> keyError) =>
        new() { Kind = PreferenceKind.Map, Item = value, KeyError = keyError };

    /// <summary>
    /// Returns the rule with the required flag set.
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The same rule, required.</returns>
    public static PreferenceRule AsRequired(PreferenceRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return rule with { Required = true };
    }
}
