// <copyright file="PiiRedactionVault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.AiOrchestrator.Privacy;

/// <summary>
/// The map between the placeholders sent to a hosted model and the values they stand for (Laravel "PiiRedactionVault"). It lives for
/// the duration of one call, in memory only: it is never stored, logged or cached.
/// </summary>
public sealed class PiiRedactionVault
{
    private readonly Dictionary<string, string> _originals = [with(StringComparer.Ordinal)];
    private readonly Dictionary<string, string> _placeholders = [with(StringComparer.Ordinal)];
    private readonly Dictionary<string, int> _sequences = [with(StringComparer.Ordinal)];

    /// <summary>Gets the number of replacements made (a value mentioned three times counts three).</summary>
    public int RedactedCount { get; private set; }

    /// <summary>Gets a value indicating whether nothing was replaced yet.</summary>
    public bool IsEmpty => _originals.Count == 0;

    /// <summary>
    /// Gets the placeholder of a value: the same value of the same type always gets the same one, so that the model can still tell
    /// that two mentions are the same person.
    /// </summary>
    /// <param name="type">The kind of data, for example EMAIL.</param>
    /// <param name="value">The value.</param>
    /// <returns>The placeholder, for example "[EMAIL_01]".</returns>
    public string TokenFor(string type, string value)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(value);
        var key = type + "|" + value;
        if (!_placeholders.TryGetValue(key, out var placeholder))
        {
            var next = _sequences.GetValueOrDefault(type) + 1;
            _sequences[type] = next;
            placeholder = string.Create(CultureInfo.InvariantCulture, $"[{type}_{next:00}]");
            _placeholders[key] = placeholder;
            _originals[placeholder] = value;
        }

        RedactedCount++;
        return placeholder;
    }

    /// <summary>Gets the value behind a placeholder; the model may have changed its case.</summary>
    /// <param name="placeholder">The placeholder.</param>
    /// <returns>The value, or <see langword="null"/> when the placeholder is not one of this call.</returns>
    public string? Original(string placeholder)
    {
        ArgumentNullException.ThrowIfNull(placeholder);
        return _originals.GetValueOrDefault(placeholder.ToUpperInvariant());
    }

    /// <inheritdoc/>
    public override string ToString() => $"{_originals.Count} entities, {RedactedCount} occurrences";
}
