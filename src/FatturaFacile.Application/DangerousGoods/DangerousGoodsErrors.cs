// <copyright file="DangerousGoodsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The failures of the dangerous goods module; the codes are translated under "problems.{code}".</summary>
public static class DangerousGoodsErrors
{
    /// <summary>A record is missing.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException NotFound(string code) => new(code, "The record was not found.", parameters: null);

    /// <summary>Builds the refusal to change an entry of the shared reference catalogue.</summary>
    /// <param name="unNumber">The UN number of the entry.</param>
    /// <returns>The exception, answered with 403.</returns>
    public static ForbiddenAccessException ReadOnlyEntry(string unNumber) =>
        new(
            "dg_catalog_entry_read_only",
            "Entries of the reference catalogue cannot be changed.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["un_number"] = unNumber });

    /// <summary>A business rule refuses the request.</summary>
    /// <param name="code">The code.</param>
    /// <param name="values">The values of the message.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Rule(string code, params (string Key, object? Value)[] values) =>
        new(code, "The dangerous goods rules refuse the request: " + code + ".", values.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal));
}
