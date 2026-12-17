// <copyright file="ComplaintDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>A customer complaint with its investigation, links and reply.</summary>
public sealed record ComplaintDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the customer name.</summary>
    public string CustomerName { get; init; } = string.Empty;

    /// <summary>Gets the contact.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets the customer reference.</summary>
    public string? Reference { get; init; }

    /// <summary>Gets the product concerned.</summary>
    public string? ProductDescription { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the severity.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the owner.</summary>
    public Guid? OwnerId { get; init; }

    /// <summary>Gets the root cause.</summary>
    public string? RootCause { get; init; }

    /// <summary>Gets the linked non-conformity.</summary>
    public Guid? NonconformityId { get; init; }

    /// <summary>Gets the linked action.</summary>
    public Guid? CapaActionId { get; init; }

    /// <summary>Gets the reply to the customer.</summary>
    public string? ReplyText { get; init; }

    /// <summary>Gets who answered.</summary>
    public Guid? RepliedBy { get; init; }

    /// <summary>Gets who closed or rejected it.</summary>
    public Guid? ClosedBy { get; init; }

    /// <summary>Gets the closure notes or the rejection reason.</summary>
    public string? ClosureNotes { get; init; }

    /// <summary>Gets the day of reception.</summary>
    public DateOnly ReceivedAt { get; init; }

    /// <summary>Gets when the customer was answered.</summary>
    public DateTime? RepliedAt { get; init; }

    /// <summary>Gets when it was closed or rejected.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }
}
