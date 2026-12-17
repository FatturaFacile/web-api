// <copyright file="TeleworkAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>A cross-border worker near or over the remote work cap.</summary>
public sealed record TeleworkAlertDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the share used.</summary>
    public decimal PercentageYtd { get; init; }

    /// <summary>Gets the alert level.</summary>
    public string AlertLevel { get; init; } = string.Empty;
}
