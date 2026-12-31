// <copyright file="IntercompanyReconciliationBatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A reconciliation batch.
/// </summary>
public sealed record IntercompanyReconciliationBatchDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the group.</summary>
    public Guid GroupId { get; init; }

    /// <summary>Gets the date of the balances.</summary>
    public DateOnly AsOfDate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the totals.</summary>
    public IntercompanyBatchTotalsDto Totals { get; init; } = new();

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the items, present when a single batch is read.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<IntercompanyReconciliationItemDto>? Items { get; init; }
}
