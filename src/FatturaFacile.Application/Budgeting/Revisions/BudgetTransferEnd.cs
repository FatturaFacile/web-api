// <copyright file="BudgetTransferEnd.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>One side of a transfer between lines.</summary>
public sealed record BudgetTransferEnd
{
    /// <summary>Gets the account.</summary>
    public Optional<Guid?> AccountId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Optional<Guid?> ProjectId { get; init; }
}
