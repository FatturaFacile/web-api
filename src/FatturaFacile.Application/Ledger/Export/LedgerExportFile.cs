// <copyright file="LedgerExportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Export;

/// <summary>
/// A generated export file.
/// </summary>
/// <param name="Content">The bytes of the file.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="FileName">The suggested file name.</param>
public sealed record LedgerExportFile(ReadOnlyMemory<byte> Content, string ContentType, string FileName);
