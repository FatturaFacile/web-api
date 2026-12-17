// <copyright file="QmcWorkOrderTaskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>A checklist step of a work order.</summary>
public sealed record QmcWorkOrderTaskDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the step is mandatory.</summary>
    public bool IsRequired { get; init; }

    /// <summary>Gets a value indicating whether the step is done.</summary>
    public bool IsDone { get; init; }

    /// <summary>Gets who did it.</summary>
    public Guid? DoneBy { get; init; }

    /// <summary>Gets when it was done.</summary>
    public DateTime? DoneAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the position.</summary>
    public int SortOrder { get; init; }
}
