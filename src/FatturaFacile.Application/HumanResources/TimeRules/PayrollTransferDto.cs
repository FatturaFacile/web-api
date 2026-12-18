// <copyright file="PayrollTransferDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>The result of a transfer of the working time of a month to the payroll inputs.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="EmployeesProcessed">The employees with working time in the month.</param>
/// <param name="InputsUpserted">The payroll inputs created or updated.</param>
/// <param name="NightTimeBankCredits">The regular night workers credited with compensatory rest.</param>
/// <param name="Items">What was done for each employee.</param>
public sealed record PayrollTransferDto(int Year, int Month, int EmployeesProcessed, int InputsUpserted, int NightTimeBankCredits, IReadOnlyList<PayrollTransferItemDto> Items);
