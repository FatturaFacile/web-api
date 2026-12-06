// <copyright file="PreferenceRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Settings.Preferences;

/// <summary>
/// The validation rule of one preference option: its shape and constraints. Rules are nullable unless
/// <see cref="Required"/> is set (Laravel "nullable" and "required").
/// </summary>
public sealed record PreferenceRule
{
    /// <summary>
    /// Gets the shape of the option.
    /// </summary>
    public required PreferenceKind Kind { get; init; }

    /// <summary>
    /// Gets a value indicating whether the option must be present and not null.
    /// </summary>
    public bool Required { get; init; }

    /// <summary>
    /// Gets the maximum length of a text, or the maximum number of items of a list.
    /// </summary>
    public int? MaxLength { get; init; }

    /// <summary>
    /// Gets the lowest value of a number.
    /// </summary>
    public decimal? Minimum { get; init; }

    /// <summary>
    /// Gets the highest value of a number.
    /// </summary>
    public decimal? Maximum { get; init; }

    /// <summary>
    /// Gets the pattern a text must match.
    /// </summary>
    public Regex? Pattern { get; init; }

    /// <summary>
    /// Gets the values a text can have.
    /// </summary>
    public IReadOnlyList<string>? Allowed { get; init; }

    /// <summary>
    /// Gets a value indicating whether a text must be an e-mail address.
    /// </summary>
    public bool IsEmail { get; init; }

    /// <summary>
    /// Gets a value indicating whether a text must be a time zone identifier.
    /// </summary>
    public bool IsTimezone { get; init; }

    /// <summary>
    /// Gets a value indicating whether a text must be a UUID.
    /// </summary>
    public bool IsUuid { get; init; }

    /// <summary>
    /// Gets the options of an object.
    /// </summary>
    public IReadOnlyDictionary<string, PreferenceRule>? Children { get; init; }

    /// <summary>
    /// Gets the rule of the items of a list or of the values of a map.
    /// </summary>
    public PreferenceRule? Item { get; init; }

    /// <summary>
    /// Gets the check of the keys of a map: the error message of an invalid key, or <see langword="null"/>.
    /// </summary>
    public Func<string, string?>? KeyError { get; init; }
}
