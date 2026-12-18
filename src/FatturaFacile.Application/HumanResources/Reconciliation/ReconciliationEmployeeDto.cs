// <copyright file="ReconciliationEmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>The reconciliation of one employee: payable hours and anomaly counts.</summary>
public sealed record ReconciliationEmployeeDto
{
    /// <summary>Gets the employee record.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the user of the employee, when there is one.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the employee number.</summary>
    public string EmployeeNumber { get; init; } = string.Empty;

    /// <summary>Gets the full name.</summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction (CH or IT).</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the FTE ratio.</summary>
    public decimal FteRatio { get; init; }

    /// <summary>Gets how the working time of the employee is recorded; none without a user.</summary>
    public string RecordingMode { get; init; } = string.Empty;

    /// <summary>Gets the anomalies by severity.</summary>
    public AnomalyCountsDto Anomalies { get; init; } = new(0, 0);

    /// <summary>Gets the payable hours.</summary>
    public PayableHoursDto Breakdown { get; init; } = new();
}
