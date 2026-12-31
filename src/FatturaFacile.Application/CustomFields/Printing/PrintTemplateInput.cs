// <copyright file="PrintTemplateInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>The fields of a template as sent by a client; a field that was not sent keeps its value.</summary>
public sealed record PrintTemplateInput
{
    /// <summary>Gets the document type.</summary>
    public Optional<string?> DocumentType { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the language.</summary>
    public Optional<string?> Language { get; init; }

    /// <summary>Gets the brand.</summary>
    public Optional<string?> Brand { get; init; }

    /// <summary>Gets the product line.</summary>
    public Optional<string?> ProductLine { get; init; }

    /// <summary>Gets the sheet.</summary>
    public Optional<string?> PageFormat { get; init; }

    /// <summary>Gets the orientation.</summary>
    public Optional<string?> Orientation { get; init; }

    /// <summary>Gets the margins.</summary>
    public Optional<JsonElement?> Margins { get; init; }

    /// <summary>Gets the fonts.</summary>
    public Optional<JsonElement?> Fonts { get; init; }

    /// <summary>Gets the colours.</summary>
    public Optional<JsonElement?> Palette { get; init; }

    /// <summary>Gets the blocks.</summary>
    public Optional<JsonElement?> Blocks { get; init; }

    /// <summary>Gets the style sheet.</summary>
    public Optional<string?> CustomCss { get; init; }

    /// <summary>Gets a value indicating whether it becomes the default.</summary>
    public Optional<bool?> IsDefault { get; init; }

    /// <summary>Gets a value indicating whether it can be used.</summary>
    public Optional<bool?> IsActive { get; init; }
}
