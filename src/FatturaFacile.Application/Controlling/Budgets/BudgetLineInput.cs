// <copyright file="BudgetLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>A line of the bulk edit: its months, or an annual total with a distribution driver. Only the sent fields change.</summary>
public sealed record BudgetLineInput
{
    /// <summary>Gets the line to change; a new line when absent.</summary>
    public Optional<Guid?> Id { get; init; }

    /// <summary>Gets the nature, required for a new line.</summary>
    public Optional<string?> NatureType { get; init; }

    /// <summary>Gets the account code.</summary>
    public Optional<string?> AccountCode { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the job.</summary>
    public Optional<Guid?> JobId { get; init; }

    /// <summary>Gets the product family.</summary>
    public Optional<Guid?> ProductFamilyId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the sales agent.</summary>
    public Optional<Guid?> SalesAgentId { get; init; }

    /// <summary>Gets the production department.</summary>
    public Optional<Guid?> ProductionDepartmentId { get; init; }

    /// <summary>Gets the country.</summary>
    public Optional<string?> CountryCode { get; init; }

    /// <summary>Gets the region.</summary>
    public Optional<string?> RegionCode { get; init; }

    /// <summary>Gets the planned quantity.</summary>
    public Optional<decimal?> TargetQuantity { get; init; }

    /// <summary>Gets the planned margin percentage.</summary>
    public Optional<decimal?> TargetMarginPercent { get; init; }

    /// <summary>Gets the annual total to spread.</summary>
    public Optional<decimal?> AnnualTotal { get; init; }

    /// <summary>Gets the distribution driver.</summary>
    public Optional<string?> DistributionDriver { get; init; }

    /// <summary>Gets the weights of the custom distribution.</summary>
    public Optional<IReadOnlyList<decimal>?> Weights { get; init; }

    /// <summary>Gets the sent months by number (1 to 12); a sent null counts as zero.</summary>
    public IReadOnlyDictionary<int, decimal> Months { get; init; } = new Dictionary<int, decimal>();
}
