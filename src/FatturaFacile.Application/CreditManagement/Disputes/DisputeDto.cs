// <copyright file="DisputeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>A dispute raised by a customer on an invoice.</summary>
public sealed record DisputeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the collection case the dispute joined.</summary>
    public Guid? CaseId { get; init; }

    /// <summary>Gets the disputed invoice.</summary>
    public Guid? InvoiceId { get; init; }

    /// <summary>Gets the amount in dispute.</summary>
    public decimal DisputedAmount { get; init; }

    /// <summary>Gets the reason: pricing, quality, delivery, duplicate or other.</summary>
    public string ReasonCode { get; init; } = string.Empty;

    /// <summary>Gets the status: open, under_review, upheld or rejected.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the day the dispute was raised.</summary>
    public DateOnly OpenedOn { get; init; }

    /// <summary>Gets the day the dispute was decided.</summary>
    public DateOnly? ResolvedOn { get; init; }

    /// <summary>Gets the amount credited to the customer.</summary>
    public decimal? CreditedAmount { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the note of the decision.</summary>
    public string? ResolutionNote { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the time of the last change.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }
}
