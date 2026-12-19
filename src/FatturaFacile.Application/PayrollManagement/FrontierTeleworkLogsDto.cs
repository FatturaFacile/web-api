// <copyright file="FrontierTeleworkLogsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The days a worker logged in a year with the teleworking position they lead to.</summary>
public sealed record FrontierTeleworkLogsDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the days, oldest first.</summary>
    public IReadOnlyList<FrontierWorkLogDto> Logs { get; init; } = [];

    /// <summary>Gets the teleworking position of the year.</summary>
    public FrontierTeleworkSummaryDto Summary { get; init; } = new();
}
