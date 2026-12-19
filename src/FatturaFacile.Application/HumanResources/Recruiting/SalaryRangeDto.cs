// <copyright file="SalaryRangeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The public yearly salary range of a job opening.</summary>
public sealed record SalaryRangeDto
{
    /// <summary>Gets the lowest salary.</summary>
    public decimal? Min { get; init; }

    /// <summary>Gets the highest salary.</summary>
    public decimal? Max { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = "EUR";

    /// <summary>Gets the period the salary is paid for.</summary>
    public string Period { get; init; } = "year";
}
