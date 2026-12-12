// <copyright file="RebateDirectionTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// An amount per direction of the agreements.
/// </summary>
/// <param name="Sales">The amount of the customer agreements.</param>
/// <param name="Purchase">The amount of the supplier agreements.</param>
public sealed record RebateDirectionTotalsDto(
    decimal Sales,
    decimal Purchase);
