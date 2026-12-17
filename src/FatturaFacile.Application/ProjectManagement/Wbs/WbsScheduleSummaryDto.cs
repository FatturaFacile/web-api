// <copyright file="WbsScheduleSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>The outcome of a schedule recalculation.</summary>
public sealed record WbsScheduleSummaryDto
{
    /// <summary>Gets the finish of the latest leaf.</summary>
    public DateOnly? ProjectFinish { get; init; }

    /// <summary>Gets the working days from the planned start to the finish.</summary>
    public int DurationDays { get; init; }

    /// <summary>Gets the critical leaves in order.</summary>
    public IReadOnlyList<Guid> CriticalPath { get; init; } = [];

    /// <summary>Gets the leaves whose start moved.</summary>
    public int ShiftedNodes { get; init; }

    /// <summary>Gets the number of nodes.</summary>
    public int NodeCount { get; init; }
}
