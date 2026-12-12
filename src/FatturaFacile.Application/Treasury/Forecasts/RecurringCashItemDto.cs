// <copyright file="RecurringCashItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// A recurring cash flow of the liquidity forecast, as the Laravel "RecurringCashItemResource" shows it.
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="Name">The name.</param>
/// <param name="Category">The category.</param>
/// <param name="Direction">The direction: inflow or outflow.</param>
/// <param name="Amount">The amount of every occurrence.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Frequency">The frequency: weekly, monthly, quarterly or yearly.</param>
/// <param name="NextDate">The date of the next occurrence.</param>
/// <param name="EndDate">The date after which it stops, if any.</param>
/// <param name="IsActive">Whether the item is projected.</param>
public sealed record RecurringCashItemDto(
    Guid Id,
    string Name,
    string Category,
    string Direction,
    decimal Amount,
    string Currency,
    string Frequency,
    DateOnly NextDate,
    DateOnly? EndDate,
    bool IsActive);
