// <copyright file="DataExportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataExport;

/// <summary>A file to download.</summary>
/// <param name="FileName">The download name.</param>
/// <param name="ContentType">The content type.</param>
/// <param name="Content">The content.</param>
/// <param name="RowCount">The rows of the file.</param>
public sealed record DataExportFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content, int RowCount);
