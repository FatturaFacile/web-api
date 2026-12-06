// <copyright file="SrmOrdersDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// The order figures of the SRM dashboard.
/// </summary>
/// <param name="Open">The orders with goods still to receive.</param>
/// <param name="OpenValue">The value still to receive per currency, with two decimals.</param>
/// <param name="Overdue">The open orders whose expected delivery day is past.</param>
/// <param name="OverdueValue">The value of the overdue orders per currency, with two decimals.</param>
/// <param name="OverdueList">The first five overdue orders.</param>
public sealed record SrmOrdersDto(
    int Open,
    IReadOnlyDictionary<string, string> OpenValue,
    int Overdue,
    IReadOnlyDictionary<string, string> OverdueValue,
    IReadOnlyList<SrmOverdueOrderDto> OverdueList);
