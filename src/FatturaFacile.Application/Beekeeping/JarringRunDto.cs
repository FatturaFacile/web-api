// <copyright file="JarringRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// A jarring run.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ExtractionBatchId">The extraction batch.</param>
/// <param name="JarLotCode">The jar lot code.</param>
/// <param name="JarredOn">The jarring date.</param>
/// <param name="JarFormatG">The jar format in grams.</param>
/// <param name="JarsCount">The number of jars.</param>
/// <param name="NetKg">The net honey.</param>
/// <param name="BestBefore">The best-before date.</param>
/// <param name="OriginCountry">The country of origin.</param>
/// <param name="WarehouseId">The packaging warehouse.</param>
/// <param name="StockMovements">The booked stock movements.</param>
public sealed record JarringRunDto(
    Guid Id,
    Guid ExtractionBatchId,
    string JarLotCode,
    DateOnly JarredOn,
    int JarFormatG,
    int JarsCount,
    decimal NetKg,
    DateOnly BestBefore,
    string OriginCountry,
    Guid? WarehouseId,
    IReadOnlyList<string> StockMovements);
