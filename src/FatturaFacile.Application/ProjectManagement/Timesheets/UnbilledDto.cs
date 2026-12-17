// <copyright file="UnbilledDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The approved billable hours waiting for invoicing.</summary>
public sealed record UnbilledDto
{
    /// <summary>Gets the groups by project and WBS node.</summary>
    public IReadOnlyList<UnbilledGroupDto> Groups { get; init; } = [];

    /// <summary>Gets the totals.</summary>
    public UnbilledTotalsDto Totals { get; init; } = new();
}
