// <copyright file="PickListDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>A pick list: data, HTML or PDF.</summary>
/// <param name="Wave">The wave with its routed tasks, for the data format.</param>
/// <param name="Html">The printable page.</param>
/// <param name="Pdf">The PDF bytes.</param>
/// <param name="FileName">The name of the PDF file.</param>
public sealed record PickListDocument(PickingWaveDto? Wave, string? Html, ReadOnlyMemory<byte> Pdf, string FileName);
