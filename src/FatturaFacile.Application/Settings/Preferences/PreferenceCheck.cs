// <copyright file="PreferenceCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Settings.Preferences;

/// <summary>
/// The outcome of checking a preference body against the rules of a group.
/// </summary>
/// <param name="Values">The validated options of the group; unknown options are dropped, null options are kept.</param>
/// <param name="Errors">The error messages by dotted option path.</param>
public sealed record PreferenceCheck(IReadOnlyDictionary<string, JsonElement> Values, IReadOnlyDictionary<string, IReadOnlyList<string>> Errors)
{
    /// <summary>
    /// Gets a value indicating whether the body is valid.
    /// </summary>
    public bool IsValid => Errors.Count == 0;
}
