// <copyright file="PayrollTransferItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>What the transfer to payroll did for one employee.</summary>
/// <param name="EmployeeId">The personnel record.</param>
/// <param name="UserId">The user the working time belongs to.</param>
/// <param name="WorkedMinutes">The minutes the payroll reads.</param>
/// <param name="OvertimeMinutes">The overtime minutes.</param>
/// <param name="NightMinutes">The night minutes.</param>
/// <param name="SundayHolidayMinutes">The minutes worked on a Sunday or a public holiday.</param>
/// <param name="NightCompensation">The night work compensation.</param>
/// <param name="PayrollInputs">The payroll inputs created or updated.</param>
public sealed record PayrollTransferItemDto(
    Guid EmployeeId,
    Guid UserId,
    int WorkedMinutes,
    int OvertimeMinutes,
    int NightMinutes,
    int SundayHolidayMinutes,
    NightCompensationDto NightCompensation,
    IReadOnlyList<PayrollTimeInputDto> PayrollInputs);
