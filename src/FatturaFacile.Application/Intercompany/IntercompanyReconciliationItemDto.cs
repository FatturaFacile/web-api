// <copyright file="IntercompanyReconciliationItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A reconciliation item.
/// </summary>
public sealed record IntercompanyReconciliationItemDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the batch.</summary>
    public Guid BatchId { get; init; }

    /// <summary>Gets the issuing entity.</summary>
    public Guid EntityATenantId { get; init; }

    /// <summary>Gets the name of the issuing entity.</summary>
    public string EntityAName { get; init; } = string.Empty;

    /// <summary>Gets the receiving entity.</summary>
    public Guid EntityBTenantId { get; init; }

    /// <summary>Gets the name of the receiving entity.</summary>
    public string EntityBName { get; init; } = string.Empty;

    /// <summary>Gets the issued document.</summary>
    public Guid? ADocumentId { get; init; }

    /// <summary>Gets its number.</summary>
    public string? ADocumentNumber { get; init; }

    /// <summary>Gets its date.</summary>
    public DateOnly? ADocumentDate { get; init; }

    /// <summary>Gets its currency.</summary>
    public string? ACurrency { get; init; }

    /// <summary>Gets its gross amount.</summary>
    public string? AAmount { get; init; }

    /// <summary>Gets its tax.</summary>
    public string? ATax { get; init; }

    /// <summary>Gets the supplier document.</summary>
    public Guid? BDocumentId { get; init; }

    /// <summary>Gets its number.</summary>
    public string? BDocumentNumber { get; init; }

    /// <summary>Gets its date.</summary>
    public DateOnly? BDocumentDate { get; init; }

    /// <summary>Gets its currency.</summary>
    public string? BCurrency { get; init; }

    /// <summary>Gets its gross amount.</summary>
    public string? BAmount { get; init; }

    /// <summary>Gets its tax.</summary>
    public string? BTax { get; init; }

    /// <summary>Gets the difference in the document currency.</summary>
    public string Difference { get; init; } = string.Empty;

    /// <summary>Gets the difference in the group currency.</summary>
    public string DifferenceGroupCurrency { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the anomaly type.</summary>
    public string AnomalyType { get; init; } = string.Empty;

    /// <summary>Gets the anomaly reason.</summary>
    public string? AnomalyReason { get; init; }

    /// <summary>Gets how it was matched.</summary>
    public string? MatchKind { get; init; }

    /// <summary>Gets why it was resolved.</summary>
    public string? ResolutionReason { get; init; }

    /// <summary>Gets the adjustment amount.</summary>
    public string? AdjustmentAmount { get; init; }

    /// <summary>Gets who resolved it.</summary>
    public Guid? ResolvedBy { get; init; }

    /// <summary>Gets when it was resolved.</summary>
    public DateTime? ResolvedAt { get; init; }
}
