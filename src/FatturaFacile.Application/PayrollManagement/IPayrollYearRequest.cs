// <copyright file="IPayrollYearRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A request about a payroll year with the version of the layout.</summary>
public interface IPayrollYearRequest
{
    /// <summary>Gets the year.</summary>
    public int? Year { get; }

    /// <summary>Gets the version of the layout, the default one when none.</summary>
    public string? Version { get; }
}
