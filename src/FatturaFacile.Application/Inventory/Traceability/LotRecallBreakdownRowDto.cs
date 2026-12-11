// <copyright file="LotRecallBreakdownRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// A row of the warehouse breakdown of a recall dossier: the stock of an affected lot in one bin.
/// </summary>
/// <param name="LotId">The lot.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="ItemName">The name of the item.</param>
/// <param name="ComplianceStatus">The compliance status of the lot.</param>
/// <param name="Stock">The stock position.</param>
public sealed record LotRecallBreakdownRowDto(Guid LotId, string LotNumber, string? Sku, string? ItemName, string ComplianceStatus, LotRecallStockRowDto Stock);
