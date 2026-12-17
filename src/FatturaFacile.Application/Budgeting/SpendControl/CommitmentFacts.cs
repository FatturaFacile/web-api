// <copyright file="CommitmentFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>What a document commits.</summary>
public sealed record CommitmentFacts
{
    /// <summary>Gets the document type.</summary>
    public required string SourceType { get; init; }

    /// <summary>Gets the document.</summary>
    public required Guid SourceId { get; init; }

    /// <summary>Gets the document number.</summary>
    public string? SourceNumber { get; init; }

    /// <summary>Gets the requisition of an order.</summary>
    public Guid? ParentSourceId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the date.</summary>
    public required DateOnly Date { get; init; }

    /// <summary>Gets the currency of the amounts.</summary>
    public required string Currency { get; init; }

    /// <summary>Gets the net amount.</summary>
    public required decimal Amount { get; init; }

    /// <summary>Gets the part received or invoiced.</summary>
    public decimal Consumed { get; init; }
}
