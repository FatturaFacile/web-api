// <copyright file="BudgetDriverDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>A planning driver with the amount it generates.</summary>
public sealed record BudgetDriverDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the version.</summary>
    public Guid VersionId { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the account.</summary>
    public Guid AccountId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the quantity (three decimals).</summary>
    public string Quantity { get; init; } = "0.000";

    /// <summary>Gets the rate (four decimals).</summary>
    public string Rate { get; init; } = "0.0000";

    /// <summary>Gets quantity times rate (two decimals).</summary>
    public string TotalAmount { get; init; } = "0.00";

    /// <summary>Gets the allocation rule.</summary>
    public string SpreadMethod { get; init; } = string.Empty;

    /// <summary>Gets the percentages of the percentage rule.</summary>
    public IReadOnlyList<decimal>? Percentages { get; init; }

    /// <summary>Gets the first period.</summary>
    public int StartPeriod { get; init; }

    /// <summary>Gets the last period.</summary>
    public int EndPeriod { get; init; }

    /// <summary>Gets a value indicating whether the driver writes lines.</summary>
    public bool IsActive { get; init; }
}
