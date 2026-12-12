// <copyright file="ScanFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Attachments;

/// <summary>A file to store or to answer with.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="ContentType">The MIME type.</param>
/// <param name="Content">The content.</param>
public sealed record ScanFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content);
