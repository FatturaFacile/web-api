// <copyright file="PrintPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A rendered preview: binary formats travel base 64 encoded, text formats as they are.</summary>
public sealed record PrintPreviewDto
{
    /// <summary>Gets the output format: pdf, zpl or escpos.</summary>
    public string Format { get; init; } = string.Empty;

    /// <summary>Gets the media type.</summary>
    public string MimeType { get; init; } = string.Empty;

    /// <summary>Gets the suggested file name.</summary>
    public string Filename { get; init; } = string.Empty;

    /// <summary>Gets the language of the document.</summary>
    public string Language { get; init; } = string.Empty;

    /// <summary>Gets the encoding of the content: base64 or text.</summary>
    public string Encoding { get; init; } = string.Empty;

    /// <summary>Gets the content.</summary>
    public string Content { get; init; } = string.Empty;

    /// <summary>Gets the number of pages.</summary>
    public int PageCount { get; init; }

    /// <summary>Gets a value indicating whether the XML invoice is embedded in the PDF.</summary>
    public bool XmlEmbedded { get; init; }

    /// <summary>Gets the formats the preview can be rendered in.</summary>
    public IReadOnlyList<string> Formats { get; init; } = [];
}
