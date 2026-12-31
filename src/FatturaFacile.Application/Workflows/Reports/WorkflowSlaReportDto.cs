// <copyright file="WorkflowSlaReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Reports;

/// <summary>The SLA report.</summary>
public sealed record WorkflowSlaReportDto
{
    /// <summary>Gets the period.</summary>
    public required WorkflowSlaPeriodDto Period { get; init; }

    /// <summary>Gets the totals.</summary>
    public required WorkflowSlaFiguresDto Totals { get; init; }

    /// <summary>Gets the figures by definition.</summary>
    public required IReadOnlyList<WorkflowSlaDefinitionDto> ByDefinition { get; init; }

    /// <summary>Gets the figures by node.</summary>
    public required IReadOnlyList<WorkflowSlaNodeDto> ByNode { get; init; }

    /// <summary>Gets the figures by approver.</summary>
    public required IReadOnlyList<WorkflowSlaApproverDto> ByApprover { get; init; }

    /// <summary>Gets the five slowest decided nodes.</summary>
    public required IReadOnlyList<WorkflowSlaNodeDto> Bottlenecks { get; init; }
}
