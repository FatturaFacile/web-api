// <copyright file="PriceCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.PriceChecks;

/// <summary>
/// The result of a price check (Laravel "PurchasePriceCheckService::check").
/// </summary>
/// <param name="PurchaseOrderId">The order the lines were compared with.</param>
/// <param name="TolerancePercent">The tolerance that was applied, with two decimals.</param>
/// <param name="HasDifferences">Whether any line is not "ok".</param>
/// <param name="Lines">The comparison of each line.</param>
public sealed record PriceCheckDto(Guid PurchaseOrderId, string TolerancePercent, bool HasDifferences, IReadOnlyList<PriceCheckLineDto> Lines);
