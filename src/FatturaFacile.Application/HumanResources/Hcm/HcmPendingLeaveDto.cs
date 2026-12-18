// <copyright file="HcmPendingLeaveDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Hcm;

/// <summary>A leave request that waits for approval.</summary>
/// <param name="RequestId">The request.</param>
/// <param name="Source">The module the request comes from.</param>
/// <param name="EmployeeId">The employee.</param>
/// <param name="EmployeeName">The name of the employee.</param>
/// <param name="LeaveType">The code of the leave type.</param>
/// <param name="StartDate">The first day.</param>
/// <param name="EndDate">The last day.</param>
/// <param name="RequestedDays">The days asked for.</param>
/// <param name="SubmittedAt">The instant the request was made.</param>
/// <param name="DaysWaiting">The days since the request was made.</param>
public sealed record HcmPendingLeaveDto(
    Guid RequestId,
    string Source,
    Guid EmployeeId,
    string? EmployeeName,
    string? LeaveType,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal RequestedDays,
    DateTime? SubmittedAt,
    int DaysWaiting);
