// <copyright file="AllocationRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>An allocation run.</summary>
public sealed record AllocationRunDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the year.</summary>
    public int PeriodYear { get; init; }

    /// <summary>Gets the month.</summary>
    public int PeriodMonth { get; init; }

    /// <summary>Gets the standard.</summary>
    public string AccountingStandard { get; init; } = string.Empty;

    /// <summary>Gets the algorithm.</summary>
    public string AllocationMethod { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the audit trail.</summary>
    public StepDownAuditDto? StepDownAllocations { get; init; }

    /// <summary>Gets the imputed adjustments.</summary>
    public IReadOnlyList<ImputedAdjustmentDto>? KalkulatorischeAdjustments { get; init; }

    /// <summary>Gets the number of analytical postings.</summary>
    public int AnalyticalJournalEntriesCount { get; init; }

    /// <summary>Gets who ran it.</summary>
    public Guid? ExecutedBy { get; init; }

    /// <summary>Gets when the period was closed.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets when the run was made.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the results, left out of the lists.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<PeriodResultDto>? Results { get; init; }
}
