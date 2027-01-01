// <copyright file="RtiViolations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>The business rules of the returnable transport items; the codes are the seeded "RTI.ERR." keys.</summary>
public static class RtiViolations
{
    /// <summary>The code prefix.</summary>
    public const string CodePrefix = "rti.";

    /// <summary>A broken rule (HTTP 422).</summary>
    /// <param name="key">Key of the text.</param>
    /// <param name="values">Values to apply.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException Rule(string key, params (string Name, object? Value)[] values) =>
        new(CodePrefix + key, "The returnable items operation was refused: " + key + ".", Parameters(values));

    /// <summary>A conflicting duplicate (HTTP 409).</summary>
    /// <param name="key">Key of the text.</param>
    /// <param name="values">Values to apply.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException Conflict(string key, params (string Name, object? Value)[] values) =>
        new(CodePrefix + key, "The returnable items operation conflicts: " + key + ".", Parameters(values));

    /// <summary>A missing record (HTTP 404).</summary>
    /// <param name="key">Key of the text.</param>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException NotFound(string key) =>
        new(CodePrefix + key, "The returnable items record was not found: " + key + ".", parameters: null);

    private static Dictionary<string, object?> Parameters((string Name, object? Value)[] values) =>
        (values ?? []).ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);
}
