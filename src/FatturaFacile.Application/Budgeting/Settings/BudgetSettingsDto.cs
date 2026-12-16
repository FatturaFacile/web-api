// <copyright file="BudgetSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Settings;

/// <summary>The budget control settings.</summary>
public sealed record BudgetSettingsDto
{
    /// <summary>Gets the amber threshold, percent.</summary>
    public string AmberThresholdPercent { get; init; } = "0.00";

    /// <summary>Gets the red threshold, percent.</summary>
    public string RedThresholdPercent { get; init; } = "0.00";

    /// <summary>Gets the days an approved override stays valid.</summary>
    public int OverrideValidityDays { get; init; }
}
