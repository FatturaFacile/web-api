// <copyright file="BulkPriceListItemsResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.Items;

/// <summary>
/// The outcome of a bulk save of price list items.
/// </summary>
/// <param name="Created">The number of items that were created.</param>
/// <param name="Updated">The number of items that were updated.</param>
public sealed record BulkPriceListItemsResultDto(int Created, int Updated);
