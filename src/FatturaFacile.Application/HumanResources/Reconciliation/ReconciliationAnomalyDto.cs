// <copyright file="ReconciliationAnomalyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>One anomaly of the reconciliation, bound to an employee and, when it has one, a day.</summary>
/// <param name="Code">The code (see <see cref="ReconciliationAnomalyCodes"/>).</param>
/// <param name="Severity">The severity: blocking or warning.</param>
/// <param name="EmployeeId">The employee.</param>
/// <param name="EmployeeName">The name of the employee.</param>
/// <param name="Date">The day, as yyyy-MM-dd.</param>
/// <param name="Details">The facts of the anomaly.</param>
public sealed record ReconciliationAnomalyDto(
    string Code,
    string Severity,
    Guid EmployeeId,
    string EmployeeName,
    string? Date,
    IReadOnlyDictionary<string, object?> Details)
{
    /// <summary>Gets a value indicating whether the anomaly refuses the lock of the month.</summary>
    public bool IsBlocking => string.Equals(Severity, ReconciliationAnomalyCodes.Blocking, StringComparison.Ordinal);
}
