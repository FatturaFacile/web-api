// <copyright file="BudgetPreviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Previews the budget check of a requisition before it is saved ("POST .../purchase-requisitions/budget-preview").
/// </summary>
public sealed record BudgetPreviewQuery : IQuery<RequisitionBudgetCheck>
{
    /// <summary>Gets the header cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the currency ("CHF" or "EUR").</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public Optional<int?> FiscalYear { get; init; }

    /// <summary>Gets a requisition whose commitment is left out.</summary>
    public Optional<Guid?> ExcludeRequisitionId { get; init; }

    /// <summary>Gets the lines (quantity, estimated unit price and cost center).</summary>
    public Optional<IReadOnlyList<RequisitionLineInput>?> Lines { get; init; }
}
