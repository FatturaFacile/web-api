// <copyright file="ToleranceSettingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// A delivery tolerance setting.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ScopeType">The scope: tenant, supplier, item or purchase_order_line.</param>
/// <param name="ScopeId">The record of the scope, <see langword="null"/> for the tenant default.</param>
/// <param name="ScopeLabel">The display label of the record of the scope.</param>
/// <param name="OverDeliveryTolerancePct">The over-delivery tolerance in percent.</param>
/// <param name="UnderDeliveryTolerancePct">The under-delivery tolerance in percent.</param>
/// <param name="EnforcementMode">The enforcement mode.</param>
public sealed record ToleranceSettingDto(
    Guid Id,
    string ScopeType,
    Guid? ScopeId,
    string? ScopeLabel,
    decimal OverDeliveryTolerancePct,
    decimal UnderDeliveryTolerancePct,
    string EnforcementMode);
