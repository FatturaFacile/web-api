// <copyright file="CollectionCaseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Disputes;
using FatturaFacile.Application.CreditManagement.Dunning;
using FatturaFacile.Application.CreditManagement.Promises;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>
/// A collection case: the overdue invoices of one customer worked along a dunning strategy. The invoices, the strategy and the
/// actions, promises and disputes of the case are only sent when a single case is read.
/// </summary>
public sealed record CollectionCaseDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number of the case.</summary>
    public string CaseNumber { get; init; } = string.Empty;

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the priority: low, normal or high.</summary>
    public string Priority { get; init; } = string.Empty;

    /// <summary>Gets the collector who works the case.</summary>
    public Guid? CollectorId { get; init; }

    /// <summary>Gets the dunning strategy.</summary>
    public Guid? StrategyId { get; init; }

    /// <summary>Gets the order of the last step that ran.</summary>
    public int CurrentStepOrder { get; init; }

    /// <summary>Gets the amount still owed on the invoices of the case.</summary>
    public decimal OutstandingAmount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the day the case was opened.</summary>
    public DateOnly OpenedOn { get; init; }

    /// <summary>Gets the day of the next action.</summary>
    public DateOnly? NextActionOn { get; init; }

    /// <summary>Gets the day the case was closed.</summary>
    public DateOnly? ClosedOn { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the dunning strategy with its steps, when a single case is read.</summary>
    public DunningStrategyDto? Strategy { get; init; }

    /// <summary>Gets the invoices of the case, when a single case is read.</summary>
    public IReadOnlyList<CaseInvoiceDto>? Invoices { get; init; }

    /// <summary>Gets the actions done on the case, when a single case is read.</summary>
    public IReadOnlyList<CaseActionDto>? Actions { get; init; }

    /// <summary>Gets the promises to pay of the case, when a single case is read.</summary>
    public IReadOnlyList<PromiseToPayDto>? Promises { get; init; }

    /// <summary>Gets the disputes of the case, when a single case is read.</summary>
    public IReadOnlyList<DisputeDto>? Disputes { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the time of the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
