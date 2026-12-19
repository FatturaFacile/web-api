// <copyright file="ValidateTeleworkRequestQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks a planned period of teleworking from Italy against the 25 % threshold of the year; nothing is saved.</summary>
public sealed record ValidateTeleworkRequestQuery : IQuery<FrontierTeleworkRequestCheckDto>
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the first day of the period.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public Optional<DateOnly?> EndDate { get; init; }

    /// <summary>Gets a value indicating whether Saturdays and Sundays count; they do not by default.</summary>
    public Optional<bool?> IncludeWeekends { get; init; }
}
