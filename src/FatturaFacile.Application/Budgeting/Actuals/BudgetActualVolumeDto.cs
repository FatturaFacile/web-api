// <copyright file="BudgetActualVolumeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Actuals;

/// <summary>The actual quantity of an account in a month.</summary>
public sealed record BudgetActualVolumeDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the account.</summary>
    public Guid AccountId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the month.</summary>
    public string Month { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public string Quantity { get; init; } = "0.000";

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
