// <copyright file="ToolErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Tools;

/// <summary>The errors of the calculators.</summary>
public static class ToolErrors
{
    /// <summary>There is nothing to print.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NothingToExport() =>
        new("tool_nothing_to_export", "There is nothing to export yet. Enter some data first.");
}
