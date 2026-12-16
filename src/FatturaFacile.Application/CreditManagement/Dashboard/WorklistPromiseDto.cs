// <copyright file="WorklistPromiseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>The pending promise to pay of a case on the worklist.</summary>
public sealed record WorklistPromiseDto
{
    /// <summary>Gets the promise.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the amount promised.</summary>
    public decimal PromisedAmount { get; init; }

    /// <summary>Gets the day the customer promised to pay.</summary>
    public DateOnly PromisedOn { get; init; }
}
