// <copyright file="PrintedDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>A rendered document.</summary>
/// <param name="Content">The bytes.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="FileName">The file name.</param>
public sealed record PrintedDocument(ReadOnlyMemory<byte> Content, string ContentType, string FileName)
{
    /// <summary>The media type of the PDF files.</summary>
    public const string Pdf = "application/pdf";

    /// <summary>The media type of the HTML pages.</summary>
    public const string Html = "text/html; charset=utf-8";
}
