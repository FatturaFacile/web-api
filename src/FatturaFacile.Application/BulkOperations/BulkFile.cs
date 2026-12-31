// <copyright file="BulkFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A file to download.</summary>
/// <param name="Content">The content.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="FileName">The file name.</param>
public sealed record BulkFile(ReadOnlyMemory<byte> Content, string ContentType, string FileName)
{
    /// <summary>The CSV media type.</summary>
    public const string Csv = "text/csv";

    /// <summary>The XLSX media type.</summary>
    public const string Xlsx = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
}
