// <copyright file="SpendRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>What a document asks the budget for.</summary>
public sealed record SpendRequest
{
    /// <summary>Gets the document type.</summary>
    public required string SourceType { get; init; }

    /// <summary>Gets the document.</summary>
    public Guid? SourceId { get; init; }

    /// <summary>Gets the document number.</summary>
    public string? SourceNumber { get; init; }

    /// <summary>Gets the stage.</summary>
    public required string Stage { get; init; }

    /// <summary>Gets the net amount in the budget currency.</summary>
    public required decimal Amount { get; init; }

    /// <summary>Gets the account.</summary>
    public Guid? AccountId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the date that decides the fiscal year.</summary>
    public required DateOnly Date { get; init; }

    /// <summary>Gets the requisition whose commitment the order replaces.</summary>
    public Guid? ReplacesRequisitionId { get; init; }
}
