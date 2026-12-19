// <copyright file="LmPatronSaintDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>A patron saint of an Italian city.</summary>
public sealed record LmPatronSaintDto
{
    /// <summary>Gets the month.</summary>
    public int Month { get; init; }

    /// <summary>Gets the day of the month.</summary>
    public int Day { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the province code.</summary>
    public string Province { get; init; } = string.Empty;
}
