// <copyright file="PrintBindingCategoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A category of the tree of binding fields.</summary>
public sealed class PrintBindingCategoryDto
{
    /// <summary>Gets the category.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the key of the translated label.</summary>
    public string TranslationKey { get; init; } = string.Empty;

    /// <summary>Gets the fields of the category.</summary>
    public IReadOnlyList<PrintBindingFieldDto> Children { get; init; } = [];
}
