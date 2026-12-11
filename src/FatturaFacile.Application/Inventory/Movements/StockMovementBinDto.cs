// <copyright file="StockMovementBinDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Movements;

/// <summary>
/// A bin of a stock movement, in short.
/// </summary>
/// <param name="Id">The bin.</param>
/// <param name="Code">The code.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="BinType">The bin type.</param>
public sealed record StockMovementBinDto(Guid Id, string Code, string Barcode, string BinType);
