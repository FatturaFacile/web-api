// <copyright file="BarcodeLabelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// A rendered barcode label.
/// </summary>
/// <param name="Target">The kind of record.</param>
/// <param name="Id">The record.</param>
/// <param name="Symbology">The symbology.</param>
/// <param name="Value">The value that was encoded (with its check digit).</param>
/// <param name="Format">"svg" or "png".</param>
/// <param name="Content">The SVG markup, or the PNG file encoded in base64.</param>
public sealed record BarcodeLabelDto(string Target, Guid Id, string Symbology, string Value, string Format, string Content);
