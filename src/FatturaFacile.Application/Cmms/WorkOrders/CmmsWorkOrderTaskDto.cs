// <copyright file="CmmsWorkOrderTaskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>A step of the checklist of a work order with its result.</summary>
public sealed record CmmsWorkOrderTaskDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position, from 1.</summary>
    public int Sequence { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the kind of step.</summary>
    public string TaskType { get; init; } = string.Empty;

    /// <summary>Gets the unit of a measurement.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets the lowest accepted measurement.</summary>
    public decimal? MinValue { get; init; }

    /// <summary>Gets the highest accepted measurement.</summary>
    public decimal? MaxValue { get; init; }

    /// <summary>Gets a value indicating whether completion needs the step.</summary>
    public bool IsRequired { get; init; }

    /// <summary>Gets the outcome of a check.</summary>
    public bool? ResultBoolean { get; init; }

    /// <summary>Gets the measured value.</summary>
    public decimal? ResultValue { get; init; }

    /// <summary>Gets the written answer.</summary>
    public string? ResultText { get; init; }

    /// <summary>Gets a value indicating whether the result is within limits.</summary>
    public bool? IsOk { get; init; }

    /// <summary>Gets the note.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets when the result was recorded.</summary>
    public DateTime? CompletedAt { get; init; }
}
