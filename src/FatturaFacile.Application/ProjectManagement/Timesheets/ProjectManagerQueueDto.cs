// <copyright file="ProjectManagerQueueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The entries waiting for a project manager.</summary>
public sealed record ProjectManagerQueueDto
{
    /// <summary>Gets the entries.</summary>
    public IReadOnlyList<InboxEntryDto> Entries { get; init; } = [];

    /// <summary>Gets the revenue, cost and margin.</summary>
    public MarginSummaryDto Summary { get; init; } = new();
}
