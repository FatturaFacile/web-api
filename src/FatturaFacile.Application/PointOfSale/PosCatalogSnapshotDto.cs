// <copyright file="PosCatalogSnapshotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Everything a till needs to sell offline.</summary>
/// <param name="GeneratedAt">When it was built.</param>
/// <param name="Terminal">The till.</param>
/// <param name="Warehouse">The warehouse.</param>
/// <param name="Categories">The categories.</param>
/// <param name="Products">The active products.</param>
/// <param name="PriceLists">The price lists.</param>
/// <param name="Customers">The customers.</param>
/// <param name="Lots">The lots in stock.</param>
/// <param name="Serials">The serial numbers in stock.</param>
/// <param name="VatRules">The VAT codes of the jurisdiction.</param>
public sealed record PosCatalogSnapshotDto(DateTime GeneratedAt, PosTerminalDto Terminal, PosWarehouseRow Warehouse, IReadOnlyList<PosCategoryRow> Categories, IReadOnlyList<PosProductRow> Products, IReadOnlyList<PosPriceListRow> PriceLists, IReadOnlyList<PosCustomerDto> Customers, IReadOnlyList<PosLotRow> Lots, IReadOnlyList<PosSerialRow> Serials, IReadOnlyList<PosVatRuleRow> VatRules);
