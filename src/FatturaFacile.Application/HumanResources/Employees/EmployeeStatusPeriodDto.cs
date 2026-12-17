// <copyright file="EmployeeStatusPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>The current status period of an employee.</summary>
/// <param name="StartedOn">The first day.</param>
/// <param name="EndsOn">The planned last day.</param>
/// <param name="Reason">The reason.</param>
/// <param name="PreviousStatus">The status held before.</param>
public sealed record EmployeeStatusPeriodDto(DateOnly? StartedOn, DateOnly? EndsOn, string? Reason, string? PreviousStatus);
