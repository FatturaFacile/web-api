// <copyright file="CmmsPlanTaskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>A checklist step of a plan or work order.</summary>
public sealed record CmmsPlanTaskDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the position.</summary>
    public int Sequence { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the kind of result.</summary>
    public string TaskType { get; init; } = string.Empty;

    /// <summary>Gets the unit.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets the lowest accepted value.</summary>
    public decimal? MinValue { get; init; }

    /// <summary>Gets the highest accepted value.</summary>
    public decimal? MaxValue { get; init; }

    /// <summary>Gets a value indicating whether the step must be done.</summary>
    public bool IsRequired { get; init; }
}
