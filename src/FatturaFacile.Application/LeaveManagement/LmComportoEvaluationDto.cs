// <copyright file="LmComportoEvaluationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The comporto and curtailment evaluation of an employee.</summary>
public sealed record LmComportoEvaluationDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the Italian comporto.</summary>
    public LmComportoDto ItalianComporto { get; init; } = new();

    /// <summary>Gets the Swiss curtailment.</summary>
    public LmCurtailmentDto SwissCurtailment { get; init; } = new();

    /// <summary>Gets the vacation deadline alerts.</summary>
    public IReadOnlyList<LmDeadlineAlertDto> VacationDeadlineAlerts { get; init; } = [];
}
