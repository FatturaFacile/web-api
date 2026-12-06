// <copyright file="SupplierPriceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// A price of a catalogue entry as the API returns it (Laravel "SupplierCatalogResource::price").
/// </summary>
/// <param name="Id">The price.</param>
/// <param name="Currency">The currency.</param>
/// <param name="MinQuantity">The quantity break, with four decimals.</param>
/// <param name="UnitPrice">The unit price, with four decimals.</param>
/// <param name="ValidFrom">The first day of validity.</param>
/// <param name="ValidTo">The last day of validity, or <see langword="null"/> when open ended.</param>
public sealed record SupplierPriceDto(Guid Id, string Currency, string MinQuantity, string UnitPrice, DateOnly ValidFrom, DateOnly? ValidTo);
