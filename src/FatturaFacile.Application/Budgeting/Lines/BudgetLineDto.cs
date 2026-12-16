// <copyright file="BudgetLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>A budget line.</summary>
public sealed record BudgetLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the version.</summary>
    public Guid VersionId { get; init; }

    /// <summary>Gets the account.</summary>
    public Guid AccountId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the fiscal period.</summary>
    public int Period { get; init; }

    /// <summary>Gets the amount.</summary>
    public string Amount { get; init; } = "0.00";

    /// <summary>Gets the quantity.</summary>
    public string? Quantity { get; init; }

    /// <summary>Gets the unit price.</summary>
    public string? UnitPrice { get; init; }

    /// <summary>Gets where the amount comes from.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the driver.</summary>
    public Guid? DriverId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
