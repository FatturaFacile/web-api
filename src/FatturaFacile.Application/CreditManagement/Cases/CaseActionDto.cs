// <copyright file="CaseActionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Something done on a collection case.</summary>
public sealed record CaseActionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the case.</summary>
    public Guid CaseId { get; init; }

    /// <summary>Gets the step of the strategy, for a dunning step.</summary>
    public Guid? StepId { get; init; }

    /// <summary>Gets the kind of action.</summary>
    public string ActionType { get; init; } = string.Empty;

    /// <summary>Gets the channel.</summary>
    public string? Channel { get; init; }

    /// <summary>Gets the day the action was done.</summary>
    public DateOnly PerformedOn { get; init; }

    /// <summary>Gets the user who did it.</summary>
    public Guid? PerformedBy { get; init; }

    /// <summary>Gets the fee charged to the customer.</summary>
    public decimal FeeAmount { get; init; }

    /// <summary>Gets the outcome.</summary>
    public string? Outcome { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
