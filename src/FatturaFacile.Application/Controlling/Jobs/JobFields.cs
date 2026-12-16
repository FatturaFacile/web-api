// <copyright file="JobFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>The fields shared by the creation and the change of a job (Laravel "JobRequest").</summary>
public abstract record JobFields
{
    /// <summary>Gets the code (up to 40 characters, unique in the tenant).</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name (up to 160 characters).</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the customer (a contact of the tenant).</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the sales order.</summary>
    public Optional<Guid?> SalesOrderId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the status: planned, in_progress, completed or closed.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the day the job starts.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the day the job ends, not before the start.</summary>
    public Optional<DateOnly?> EndDate { get; init; }

    /// <summary>Gets the value of the contract, zero or more.</summary>
    public Optional<decimal?> ContractValue { get; init; }

    /// <summary>Gets the estimated cost, zero or more.</summary>
    public Optional<decimal?> EstimatedCostBudget { get; init; }
}
