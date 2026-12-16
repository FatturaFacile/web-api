// <copyright file="JobDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>A job (Laravel "JobResource").</summary>
public sealed record JobDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the customer the job is for.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the sales order the job comes from.</summary>
    public Guid? SalesOrderId { get; init; }

    /// <summary>Gets the cost center that owns the job.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the day the job starts.</summary>
    public DateOnly? StartDate { get; init; }

    /// <summary>Gets the day the job ends.</summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>Gets the value of the contract.</summary>
    public decimal ContractValue { get; init; }

    /// <summary>Gets the cost the job was estimated at.</summary>
    public decimal EstimatedCostBudget { get; init; }
}
