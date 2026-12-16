// <copyright file="LimitRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>A request to change the credit limit of a customer.</summary>
public sealed record LimitRequestDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the limit in force when the request was made.</summary>
    public decimal CurrentLimit { get; init; }

    /// <summary>Gets the limit asked.</summary>
    public decimal RequestedLimit { get; init; }

    /// <summary>Gets the automatic proposal of the latest score.</summary>
    public decimal? ProposedLimit { get; init; }

    /// <summary>Gets the limit granted.</summary>
    public decimal? ApprovedLimit { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the status: pending, approved, rejected or cancelled.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the score the proposal comes from.</summary>
    public Guid? ScoreId { get; init; }

    /// <summary>Gets the reason of the request.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the user who asked.</summary>
    public Guid? RequestedBy { get; init; }

    /// <summary>Gets the user who decided.</summary>
    public Guid? DecidedBy { get; init; }

    /// <summary>Gets when the request was decided.</summary>
    public DateTime? DecidedAt { get; init; }

    /// <summary>Gets the note of the decision.</summary>
    public string? DecisionNote { get; init; }

    /// <summary>Gets the last day the limit is valid.</summary>
    public DateOnly? ValidUntil { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the time of the last change.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }
}
