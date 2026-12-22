// <copyright file="PagoPaExportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>A file the debt positions are exported to.</summary>
/// <param name="FileName">The name of the file.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="Content">The content.</param>
public sealed record PagoPaExportFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content);
