// <copyright file="SpecErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Collects the field errors of a definition, so all of them are reported at once.</summary>
public sealed class SpecErrors
{
    private readonly Dictionary<string, IReadOnlyList<string>> _errors = [with(StringComparer.Ordinal)];

    /// <summary>Gets a value indicating whether there is an error.</summary>
    public bool Any => _errors.Count > 0;

    /// <summary>Adds an error.</summary>
    /// <param name="field">The field.</param>
    /// <param name="message">The message.</param>
    public void Add(string field, string message) =>
        _errors[field] = _errors.TryGetValue(field, out var known) ? [.. known, message] : [message];

    /// <summary>Fails with every error.</summary>
    /// <exception cref="RequestValidationException">When there is an error.</exception>
    public void ThrowIfAny()
    {
        if (Any)
        {
            throw new RequestValidationException(_errors);
        }
    }
}
