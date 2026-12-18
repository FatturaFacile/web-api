// <copyright file="PayrollReconciliationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The statuses of the snapshot of a locked payroll month.</summary>
public static class PayrollReconciliationStatuses
{
    /// <summary>The latest lock of the month.</summary>
    public const string Active = "active";

    /// <summary>A lock that a later one of the same month replaced.</summary>
    public const string Superseded = "superseded";
}
