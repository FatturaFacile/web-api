// <copyright file="AgentExportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Exports;

/// <summary>
/// A compliance export ready to be downloaded.
/// </summary>
/// <param name="Content">The bytes of the file.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="FileName">The name the file is offered under.</param>
public sealed record AgentExportFile(ReadOnlyMemory<byte> Content, string ContentType, string FileName)
{
    /// <summary>The media type of the CSV exports.</summary>
    public const string CsvContentType = "text/csv; charset=UTF-8";

    /// <summary>The media type of the PDF documents.</summary>
    public const string PdfContentType = "application/pdf";
}
