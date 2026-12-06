// <copyright file="SupplierOfferDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// The offer of one supplier for an item (Laravel "SupplierPriceService::offersForSku").
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierCatalogId">The catalogue entry.</param>
/// <param name="UnitPrice">The unit price, with four decimals.</param>
/// <param name="Currency">The currency of the price.</param>
/// <param name="LeadTimeDays">The lead time in days.</param>
/// <param name="MinQuantity">The minimum order quantity, with four decimals.</param>
public sealed record SupplierOfferDto(Guid SupplierId, Guid SupplierCatalogId, string UnitPrice, string Currency, int LeadTimeDays, string MinQuantity);
