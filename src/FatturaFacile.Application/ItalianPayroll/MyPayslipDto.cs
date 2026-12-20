// <copyright file="MyPayslipDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>A payslip handed to the employee.</summary>
public sealed record MyPayslipDto
{
    /// <summary>Gets the distribution (the identifier used to open the documents).</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the period.</summary>
    public Guid PayrollPeriodId { get; init; }

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month.</summary>
    public int Month { get; init; }

    /// <summary>Gets the net salary, with two decimals.</summary>
    public string NetAmount { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the payslip can be opened.</summary>
    public bool HasCedolino { get; init; }

    /// <summary>Gets a value indicating whether the annual certification can be opened.</summary>
    public bool HasCu { get; init; }

    /// <summary>Gets when the employee first opened a document.</summary>
    public DateTime? ViewedAt { get; init; }
}
