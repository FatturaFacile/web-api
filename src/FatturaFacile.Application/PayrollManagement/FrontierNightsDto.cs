// <copyright file="FrontierNightsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The nights a frontier worker spent away from home in a year.</summary>
public sealed record FrontierNightsDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the nights away from home.</summary>
    public int NightsAway { get; init; }

    /// <summary>Gets the most nights the regime of the year allows.</summary>
    public int MaximumNightsAway { get; init; }

    /// <summary>Gets a value indicating whether the nights are within the limit.</summary>
    public bool WithinLimit { get; init; }
}
