// <copyright file="FiscalBarcodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>A barcode.</summary>
/// <param name="Symbology">The symbology.</param>
/// <param name="Data">The data.</param>
public sealed record FiscalBarcodeDto(string Symbology, string Data);
