// <copyright file="BulkDuplicateReviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A parked duplicate row.</summary>
public sealed record BulkDuplicateReviewDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the row number.</summary>
    public int RowNumber { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the duplicate key.</summary>
    public string MatchKey { get; init; } = string.Empty;

    /// <summary>Gets the matched record.</summary>
    public Guid MatchedRecordId { get; init; }

    /// <summary>Gets the parsed values.</summary>
    public BulkReviewPayload Payload { get; init; } = new();

    /// <summary>Gets when it was resolved.</summary>
    public DateTime? ResolvedAt { get; init; }
}
