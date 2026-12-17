// <copyright file="CmmsPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>A preventive maintenance plan.</summary>
public sealed record CmmsPlanDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the asset identifier.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the asset.</summary>
    public CmmsAssetReferenceDto? Asset { get; init; }

    /// <summary>Gets the trigger.</summary>
    public string TriggerType { get; init; } = string.Empty;

    /// <summary>Gets the calendar interval.</summary>
    public int? TimeInterval { get; init; }

    /// <summary>Gets the calendar unit.</summary>
    public string? TimeUnit { get; init; }

    /// <summary>Gets the meter units between two executions.</summary>
    public decimal? UsageInterval { get; init; }

    /// <summary>Gets the days of advance notice.</summary>
    public int AdvanceNoticeDays { get; init; }

    /// <summary>Gets the days of tolerance.</summary>
    public int ToleranceDays { get; init; }

    /// <summary>Gets the estimated minutes.</summary>
    public int EstimatedDurationMinutes { get; init; }

    /// <summary>Gets the required skills.</summary>
    public IReadOnlyList<string> RequiredSkills { get; init; } = [];

    /// <summary>Gets the safety instructions.</summary>
    public string? SafetyInstructions { get; init; }

    /// <summary>Gets the lock-out/tag-out procedure.</summary>
    public string? LotoProcedure { get; init; }

    /// <summary>Gets the priority.</summary>
    public string Priority { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the plan is active.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the next due date.</summary>
    public DateOnly? NextDueDate { get; init; }

    /// <summary>Gets the next due meter reading.</summary>
    public decimal? NextDueReading { get; init; }

    /// <summary>Gets the date of the last execution.</summary>
    public DateOnly? LastCompletedAt { get; init; }

    /// <summary>Gets the reading of the last execution.</summary>
    public decimal? LastCompletedReading { get; init; }

    /// <summary>Gets when the last work order was generated.</summary>
    public DateTime? LastGeneratedAt { get; init; }

    /// <summary>Gets the checklist.</summary>
    public IReadOnlyList<CmmsPlanTaskDto> Tasks { get; init; } = [];

    /// <summary>Gets the spare parts.</summary>
    public IReadOnlyList<CmmsPlanPartDto> Parts { get; init; } = [];

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
