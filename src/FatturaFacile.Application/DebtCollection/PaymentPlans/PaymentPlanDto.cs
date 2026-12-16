// <copyright file="PaymentPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.PaymentPlans;

/// <summary>A payment plan agreed with a customer.</summary>
public sealed record PaymentPlanDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer; <see langword="null"/> when the customer no longer exists.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the total the plan repays.</summary>
    public decimal TotalAmount { get; init; }

    /// <summary>Gets the first day of the plan.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the last day of the plan.</summary>
    public DateOnly EndDate { get; init; }

    /// <summary>Gets the status: active, completed, defaulted or cancelled.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the open items the plan covers; empty when it covers every item of the customer.</summary>
    public IReadOnlyList<Guid> ReceivableItemIds { get; init; } = [];

    /// <summary>Gets the installments.</summary>
    public IReadOnlyList<PlanInstallmentDto> Installments { get; init; } = [];

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
