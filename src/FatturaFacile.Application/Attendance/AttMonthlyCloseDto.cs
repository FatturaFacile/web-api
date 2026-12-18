// <copyright file="AttMonthlyCloseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The result of a monthly close.</summary>
public sealed record AttMonthlyCloseDto
{
    /// <summary>Gets the employees that were closed.</summary>
    public IReadOnlyList<AttClosedEmployeeDto> Closed { get; init; } = [];

    /// <summary>Gets the employees that could not be closed.</summary>
    public IReadOnlyList<AttBlockedEmployeeDto> Blocked { get; init; } = [];
}
