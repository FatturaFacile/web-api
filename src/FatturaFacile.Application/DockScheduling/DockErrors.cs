// <copyright file="DockErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The refusals of the dock scheduling module; the codes are those of the Laravel module.</summary>
public static class DockErrors
{
    /// <summary>Builds a refusal answered with 409.</summary>
    /// <param name="code">The code.</param>
    /// <param name="message">The message.</param>
    /// <param name="context">The context.</param>
    /// <returns>The result.</returns>
    public static ConflictException Conflict(string code, string message, params (string Name, object? Value)[] context) => new(code, message, Parameters(context));

    /// <summary>Builds a refusal answered with 422.</summary>
    /// <param name="code">The code.</param>
    /// <param name="message">The message.</param>
    /// <param name="context">The context.</param>
    /// <returns>The result.</returns>
    public static FieldRuleViolationException Rule(string code, string message, params (string Name, object? Value)[] context) => new(code, code, message, Parameters(context));

    /// <summary>Builds a refusal answered with 404.</summary>
    /// <param name="code">The code.</param>
    /// <param name="message">The message.</param>
    /// <returns>The result.</returns>
    public static EntityNotFoundException NotFound(string code, string message) => new(code, message, parameters: null);

    /// <summary>Builds a refusal answered with 410.</summary>
    /// <param name="code">The code.</param>
    /// <param name="message">The message.</param>
    /// <returns>The result.</returns>
    public static GoneException Gone(string code, string message) => new(code, message);

    private static Dictionary<string, object?> Parameters((string Name, object? Value)[] context) => context.ToDictionary(c => c.Name, c => c.Value, StringComparer.Ordinal);
}
