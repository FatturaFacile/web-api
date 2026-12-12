// <copyright file="CashForecastLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// An expected cash flow of a stored forecast.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="ProjectedDate">The day the flow is expected on.</param>
/// <param name="SourceCategory">The source category: ar_invoices or ap_procurement.</param>
/// <param name="FlowType">The direction: inflow or outflow.</param>
/// <param name="ConfidenceWeight">How sure the flow is, from 0 to 1.</param>
/// <param name="ExpectedAmount">The expected amount.</param>
/// <param name="WeightedAmount">The expected amount weighted by the confidence.</param>
/// <param name="Currency">The currency.</param>
/// <param name="SourceReference">The reference of the source record, if any.</param>
/// <param name="SourceEntityId">The source record, if any.</param>
public sealed record CashForecastLineDto(
    Guid Id,
    DateOnly ProjectedDate,
    string SourceCategory,
    string FlowType,
    decimal ConfidenceWeight,
    decimal ExpectedAmount,
    decimal WeightedAmount,
    string Currency,
    string? SourceReference,
    Guid? SourceEntityId);
