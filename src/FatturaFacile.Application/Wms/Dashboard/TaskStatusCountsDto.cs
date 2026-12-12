// <copyright file="TaskStatusCountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// A count of open WMS tasks per status.
/// </summary>
/// <param name="Open">The tasks not assigned yet.</param>
/// <param name="Assigned">The tasks assigned to an operator.</param>
/// <param name="InProgress">The tasks being worked on.</param>
public sealed record TaskStatusCountsDto(int Open, int Assigned, int InProgress)
{
    /// <summary>Gets the counts without open tasks.</summary>
    public static TaskStatusCountsDto Empty { get; } = new(Open: 0, Assigned: 0, InProgress: 0);
}
