// <copyright file="PosPriceListRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A price list usable at the till.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="Currency">The currency.</param>
/// <param name="IsDefault">Whether it is the default list.</param>
/// <param name="Items">The prices, including those inherited from parent lists.</param>
public sealed record PosPriceListRow(Guid Id, string Name, string Currency, bool IsDefault, IReadOnlyList<PosPriceRow> Items);
