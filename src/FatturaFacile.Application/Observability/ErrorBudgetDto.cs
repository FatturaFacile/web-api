// <copyright file="ErrorBudgetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The error budget of an objective.</summary>
/// <param name="AllowedPercent">The unavailability allowed.</param>
/// <param name="ConsumedPercent">The unavailability so far.</param>
/// <param name="RemainingPercent">The share of the budget left.</param>
/// <param name="RemainingMinutes">The minutes left.</param>
/// <param name="TotalMinutes">The minutes of the whole budget.</param>
public sealed record ErrorBudgetDto(double AllowedPercent, double ConsumedPercent, double RemainingPercent, double RemainingMinutes, double TotalMinutes);
