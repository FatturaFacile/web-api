// <copyright file="ComparisonAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The offer a strategy picks for a material.</summary>
/// <param name="LineKey">The line key.</param>
/// <param name="ItemId">The item id.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="RequestedQuantity">The requested quantity.</param>
/// <param name="EffectiveQuantity">The effective quantity.</param>
/// <param name="NetUnit">The net unit.</param>
/// <param name="TotalNet">The total net.</param>
/// <param name="TotalList">The total list.</param>
/// <param name="DutyRatePercent">The duty rate percent.</param>
/// <param name="TotalLanded">The total landed.</param>
/// <param name="LeadTimeDays">The lead time days.</param>
/// <param name="MoqPenalty">The moq penalty.</param>
/// <param name="Fallback">The fallback.</param>
public sealed record ComparisonAllocationDto(
    string LineKey,
    Guid ItemId,
    Guid SupplierId,
    string? SupplierName,
    decimal RequestedQuantity,
    decimal EffectiveQuantity,
    decimal NetUnit,
    decimal TotalNet,
    decimal TotalList,
    decimal DutyRatePercent,
    decimal TotalLanded,
    int? LeadTimeDays,
    bool MoqPenalty,
    bool Fallback);
