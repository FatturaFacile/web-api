// <copyright file="BulkFileInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The analysis of an uploaded file.</summary>
/// <param name="Name">The file name.</param>
/// <param name="Size">The size in bytes.</param>
/// <param name="Extension">"csv" or "xlsx".</param>
/// <param name="Delimiter">The delimiter.</param>
/// <param name="Encoding">The encoding.</param>
/// <param name="Headers">The column headers.</param>
/// <param name="TotalRows">The number of data rows.</param>
public sealed record BulkFileInfo(string Name, long Size, string Extension, string Delimiter, string Encoding, IReadOnlyList<string> Headers, int TotalRows);
