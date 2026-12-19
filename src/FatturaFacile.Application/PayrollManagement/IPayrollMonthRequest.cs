// <copyright file="IPayrollMonthRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A request about a payroll month.</summary>
public interface IPayrollMonthRequest
{
    /// <summary>Gets the year.</summary>
    public int? Year { get; }

    /// <summary>Gets the month.</summary>
    public int? Month { get; }
}
