// <copyright file="ValuationWarehouseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// The value of the stock of one warehouse in a valuation report.
/// </summary>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="WarehouseCode">The code of the warehouse.</param>
/// <param name="TotalValue">The value of what the warehouse holds.</param>
public sealed record ValuationWarehouseDto(Guid WarehouseId, string WarehouseCode, decimal TotalValue);
