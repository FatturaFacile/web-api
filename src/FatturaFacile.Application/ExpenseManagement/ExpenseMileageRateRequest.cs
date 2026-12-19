// <copyright file="ExpenseMileageRateRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The question put to a jurisdiction: which cost per kilometre applies.</summary>
/// <param name="VehicleClassCode">The code of the vehicle in the rate tables.</param>
/// <param name="OnDate">The day of the journey.</param>
/// <param name="AnnualKmBracket">The yearly kilometres bracket of the table, when the employee names one.</param>
/// <param name="RequestedSource">The table the employee asks for.</param>
/// <param name="PolicyRatePerKm">The rate of the expense policy of the company.</param>
public sealed record ExpenseMileageRateRequest(string VehicleClassCode, DateOnly OnDate, int? AnnualKmBracket, string? RequestedSource, decimal? PolicyRatePerKm);
