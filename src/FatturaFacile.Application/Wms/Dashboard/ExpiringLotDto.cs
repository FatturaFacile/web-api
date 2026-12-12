// <copyright file="ExpiringLotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// A lot with stock on hand that expires within the horizon or has already expired.
/// </summary>
/// <param name="LotId">The lot.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="StockItemId">The item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="ExpiresOn">The expiration date, or the best before date when there is none ("yyyy-MM-dd").</param>
/// <param name="DaysLeft">The days left, negative when expired.</param>
/// <param name="Quantity">The quantity on hand, four decimals.</param>
/// <param name="IsQuarantined">Whether the lot is in quarantine.</param>
public sealed record ExpiringLotDto(Guid LotId, string LotNumber, Guid StockItemId, string Sku, string Name, string ExpiresOn, int DaysLeft, string Quantity, bool IsQuarantined);
