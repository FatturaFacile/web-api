// <copyright file="PayrollRunStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The status of a payroll run.</summary>
public static class PayrollRunStatuses
{
    /// <summary>A run that can still be recalculated.</summary>
    public const string Draft = "Draft";

    /// <summary>A run whose payslips are calculated and wait for the approval.</summary>
    public const string Calculated = "Calculated";

    /// <summary>A run approved for the closing.</summary>
    public const string Approved = "Approved";

    /// <summary>A closed run: its payslips feed the certificates and the statements.</summary>
    public const string Final = "Final";
}
