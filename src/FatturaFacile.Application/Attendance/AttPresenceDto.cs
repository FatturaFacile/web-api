// <copyright file="AttPresenceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>Who is working, on a break or out right now.</summary>
public sealed record AttPresenceDto
{
    /// <summary>Gets the employees of the requested state.</summary>
    public IReadOnlyList<AttPresenceEmployeeDto> Employees { get; init; } = [];

    /// <summary>Gets the head count per state, over every employee and not only the requested state.</summary>
    public AttPresenceTotalsDto Totals { get; init; } = new();
}
