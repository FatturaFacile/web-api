// <copyright file="PrintBindingFieldDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A data field a template can bind.</summary>
public sealed class PrintBindingFieldDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the path with its braces.</summary>
    public string FieldPath { get; init; } = string.Empty;

    /// <summary>Gets the path without braces.</summary>
    public string Path { get; init; } = string.Empty;

    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the key of the translated label.</summary>
    public string TranslationKey { get; init; } = string.Empty;

    /// <summary>Gets the data type.</summary>
    public string DataType { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the field is a standard field.</summary>
    public bool IsSystem { get; init; }

    /// <summary>Gets the formula of a calculated field.</summary>
    public string? CalculationFormula { get; init; }

    /// <summary>Gets the expression that decides whether the field is shown.</summary>
    public string? ConditionalVisibilityExpression { get; init; }

    /// <summary>Gets the formatting rule.</summary>
    public JsonElement? LocalizedFormatRule { get; init; }
}
