// <copyright file="JointCommissionReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The report for the joint commission of a construction agreement: the hours balance of the employees paid by the hour.</summary>
public sealed record JointCommissionReportDto
{
    /// <summary>Gets the code of the collective agreement.</summary>
    public string AgreementCode { get; init; } = string.Empty;

    /// <summary>Gets the accounting year.</summary>
    public int AccountingYear { get; init; }

    /// <summary>Gets the first day of the accounting year.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the last day of the accounting year.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the total planned hours.</summary>
    public string TotalPlannedHours { get; init; } = "0.00";

    /// <summary>Gets the total worked hours.</summary>
    public string TotalWorkedHours { get; init; } = "0.00";

    /// <summary>Gets the total balance.</summary>
    public string TotalBalanceHours { get; init; } = "0.00";

    /// <summary>Gets the employees.</summary>
    public IReadOnlyList<ConstructionHoursDto> Employees { get; init; } = [];
}
