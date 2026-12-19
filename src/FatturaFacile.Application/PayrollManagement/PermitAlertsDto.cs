// <copyright file="PermitAlertsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The audit of the permits of the employees on a day.</summary>
public sealed record PermitAlertsDto
{
    /// <summary>Gets the day of the audit.</summary>
    public DateOnly AsOf { get; init; }

    /// <summary>Gets the warning window in days.</summary>
    public int WarningDays { get; init; }

    /// <summary>Gets the number of expired permits.</summary>
    public int ExpiredCount { get; init; }

    /// <summary>Gets the number of permits about to expire.</summary>
    public int ExpiringCount { get; init; }

    /// <summary>Gets the alerts, the earliest end first.</summary>
    public IReadOnlyList<PermitAlertDto> Alerts { get; init; } = [];
}
