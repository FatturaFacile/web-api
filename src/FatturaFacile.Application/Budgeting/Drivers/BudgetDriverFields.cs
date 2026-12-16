// <copyright file="BudgetDriverFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>The fields of a driver form.</summary>
public abstract record BudgetDriverFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the account.</summary>
    public Optional<Guid?> AccountId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the rate.</summary>
    public Optional<decimal?> Rate { get; init; }

    /// <summary>Gets the allocation rule.</summary>
    public Optional<string?> SpreadMethod { get; init; }

    /// <summary>Gets the percentages.</summary>
    public Optional<IReadOnlyList<decimal>?> Percentages { get; init; }

    /// <summary>Gets the first period.</summary>
    public Optional<int?> StartPeriod { get; init; }

    /// <summary>Gets the last period.</summary>
    public Optional<int?> EndPeriod { get; init; }

    /// <summary>Gets a value indicating whether the driver writes lines.</summary>
    public Optional<bool?> IsActive { get; init; }
}
