// <copyright file="PackingListDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// A packing list: data, HTML or PDF.
/// </summary>
/// <param name="Data">The list, for the data format.</param>
/// <param name="Html">The printable page.</param>
/// <param name="Pdf">The PDF bytes.</param>
/// <param name="FileName">The name of the PDF file.</param>
public sealed record PackingListDocument(PackingSessionListDto? Data, string? Html, ReadOnlyMemory<byte> Pdf, string FileName);
