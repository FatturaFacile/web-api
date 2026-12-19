// <copyright file="ListAciRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Lists the cost-per-kilometre rates of the ACI and TCS tables.</summary>
/// <param name="Source">The table to narrow to.</param>
/// <param name="VehicleCode">The vehicle code to narrow to.</param>
/// <param name="Fuel">The fuel to narrow to.</param>
/// <param name="VehicleClass">The vehicle class to narrow to.</param>
/// <param name="Search">The text to look for in the make, model and code.</param>
/// <param name="OnDate">The day the rate must apply on.</param>
public sealed record ListAciRatesQuery(string? Source, string? VehicleCode, string? Fuel, string? VehicleClass, string? Search, DateOnly? OnDate)
    : IQuery<IReadOnlyList<ExpenseAciRateDto>>;
