// <copyright file="BarcodeImage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Barcodes;

/// <summary>
/// A rendered barcode image.
/// </summary>
/// <param name="Content">The bytes of the image.</param>
/// <param name="ContentType">The media type of the image.</param>
/// <param name="Value">The final encoded value (with the EAN check digit added when it was missing).</param>
/// <param name="Type">The wire name of the barcode type.</param>
public sealed record BarcodeImage(ReadOnlyMemory<byte> Content, string ContentType, string Value, string Type);
