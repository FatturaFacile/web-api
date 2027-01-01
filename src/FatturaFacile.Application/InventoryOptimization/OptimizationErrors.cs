// <copyright file="OptimizationErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The optimization errors.</summary>
public static class OptimizationErrors
{
    /// <summary>The code prefix.</summary>
    public const string CodePrefix = "inventory_optimization.";

    /// <summary>Runs the rule operation.</summary>
    /// <param name="key">The key.</param>
    /// <param name="values">The values.</param>
    /// <returns>The result.</returns>
    public static BusinessRuleViolationException Rule(string key, params (string Name, object? Value)[] values) =>
        new(CodePrefix + key, "The inventory optimization request was refused: " + key + ".", Map(values));

    /// <summary>Runs the conflict operation.</summary>
    /// <param name="key">The key.</param>
    /// <param name="values">The values.</param>
    /// <returns>The result.</returns>
    public static ConflictException Conflict(string key, params (string Name, object? Value)[] values) =>
        new(CodePrefix + key, "The inventory optimization request conflicts with the current state: " + key + ".", Map(values));

    /// <summary>Runs the not found operation.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The result.</returns>
    public static EntityNotFoundException NotFound(string key) => new(CodePrefix + key, "The record was not found: " + key + ".", parameters: null);

    private static Dictionary<string, object?> Map((string Name, object? Value)[] values) =>
        values.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);
}
