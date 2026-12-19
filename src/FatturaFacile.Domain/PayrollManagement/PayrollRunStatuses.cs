// <copyright file="PayrollRunStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The status of a payroll run.</summary>
public static class PayrollRunStatuses
{
    /// <summary>A run that can still be recalculated.</summary>
    public const string Draft = "Draft";

    /// <summary>A closed run: its payslips feed the certificates and the statements.</summary>
    public const string Final = "Final";
}
