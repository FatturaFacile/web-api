// <copyright file="BarcodeSymbol.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Models;

namespace FatturaFacile.Application.Inventory.Barcodes;

/// <summary>
/// An encoded barcode: the normalized value plus either a row of modules (true is a bar) or a QR matrix.
/// </summary>
/// <param name="Value">The normalized value that was encoded.</param>
/// <param name="Linear">The modules of a one-dimensional symbol, from left to right; <see langword="null"/> for a matrix.</param>
/// <param name="Matrix">The modules of a matrix symbol; <see langword="null"/> for a linear symbol.</param>
public sealed record BarcodeSymbol(string Value, IReadOnlyList<bool>? Linear, QrCodeMatrix? Matrix)
{
    /// <summary>
    /// Gets a value indicating whether the symbol is a matrix.
    /// </summary>
    public bool IsMatrix => Matrix is not null;
}
