// <copyright file="PrintTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>A print template.</summary>
public sealed record PrintTemplateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the document type.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name (a translation key for system templates).</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the language.</summary>
    public string? Language { get; init; }

    /// <summary>Gets the brand.</summary>
    public string? Brand { get; init; }

    /// <summary>Gets the product line.</summary>
    public string? ProductLine { get; init; }

    /// <summary>Gets the sheet.</summary>
    public string PageFormat { get; init; } = string.Empty;

    /// <summary>Gets the orientation.</summary>
    public string Orientation { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it is the default of its scope.</summary>
    public bool IsDefault { get; init; }

    /// <summary>Gets a value indicating whether it is a read only system template.</summary>
    public bool IsSystem { get; init; }

    /// <summary>Gets a value indicating whether it can be used.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the version.</summary>
    public int Version { get; init; }

    /// <summary>Gets the margins (an object).</summary>
    public JsonElement Margins { get; init; }

    /// <summary>Gets the fonts (an object).</summary>
    public JsonElement Fonts { get; init; }

    /// <summary>Gets the colours (an object).</summary>
    public JsonElement Palette { get; init; }

    /// <summary>Gets the blocks; absent in lists.</summary>
    public JsonElement? Blocks { get; init; }

    /// <summary>Gets the style sheet; absent in lists.</summary>
    public string? CustomCss { get; init; }

    /// <summary>Gets when the template was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
