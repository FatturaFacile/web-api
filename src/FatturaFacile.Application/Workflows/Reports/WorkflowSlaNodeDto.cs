// <copyright file="WorkflowSlaNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Reports;

/// <summary>The waiting time of one node.</summary>
/// <param name="NodeId">The node.</param>
/// <param name="NodeName">The name.</param>
/// <param name="Steps">The steps.</param>
/// <param name="Overdue">The open steps past their limit.</param>
/// <param name="Open">The open steps.</param>
/// <param name="AvgHoursToDecide">The average hours to decide.</param>
public sealed record WorkflowSlaNodeDto(Guid NodeId, string NodeName, int Steps, int Overdue, int Open, decimal? AvgHoursToDecide);
