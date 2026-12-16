// <copyright file="PromiseToPayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Promises;

/// <summary>A promise to pay of a customer on a collection case.</summary>
public sealed record PromiseToPayDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the case.</summary>
    public Guid CaseId { get; init; }

    /// <summary>Gets the amount promised.</summary>
    public decimal PromisedAmount { get; init; }

    /// <summary>Gets the day the customer promised to pay.</summary>
    public DateOnly PromisedOn { get; init; }

    /// <summary>Gets the status: pending, kept, broken or cancelled.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the amount the customer paid.</summary>
    public decimal? PaidAmount { get; init; }

    /// <summary>Gets the day the promise was closed.</summary>
    public DateOnly? ResolvedOn { get; init; }

    /// <summary>Gets the user who recorded the promise.</summary>
    public Guid? RecordedBy { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
