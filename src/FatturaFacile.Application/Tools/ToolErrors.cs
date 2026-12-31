// <copyright file="ToolErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Tools;

/// <summary>The errors of the calculators and of the QR tools.</summary>
public static class ToolErrors
{
    /// <summary>There is nothing to print.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NothingToExport() =>
        new("tool_nothing_to_export", "There is nothing to export yet. Enter some data first.");

    /// <summary>Required data is missing or wrong.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException Incomplete() =>
        new("tool_input_incomplete", "Complete or correct the data before exporting.");

    /// <summary>A text cannot be printed with the fonts of the document.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException UnprintableCharacters() =>
        new("tool_unprintable_characters", "Some characters cannot be printed.");
}
