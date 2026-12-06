// <copyright file="SupplierOffer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// The valid offer of one supplier for an item and a quantity.
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierCatalogId">The catalogue entry.</param>
/// <param name="UnitPrice">The unit price of the price break that applies.</param>
/// <param name="Currency">The currency of the price.</param>
/// <param name="LeadTimeDays">The lead time of the entry in days.</param>
/// <param name="MinQuantity">The minimum order quantity of the entry.</param>
public sealed record SupplierOffer(Guid SupplierId, Guid SupplierCatalogId, decimal UnitPrice, string Currency, int LeadTimeDays, decimal MinQuantity);
