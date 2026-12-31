// <copyright file="BeekeepingFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// A generated beekeeping file.
/// </summary>
/// <param name="Content">The bytes.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="FileName">The file name.</param>
public sealed record BeekeepingFile(ReadOnlyMemory<byte> Content, string ContentType, string FileName)
{
    /// <summary>The media type of the PDF documents.</summary>
    public const string Pdf = "application/pdf";

    /// <summary>The media type of the CSV export.</summary>
    public const string Csv = "text/csv; charset=UTF-8";

    /// <summary>The media type of the XML export.</summary>
    public const string Xml = "application/xml; charset=UTF-8";
}
