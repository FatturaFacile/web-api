// <copyright file="GetWorkflowSlaReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Reports;

/// <summary>The SLA report of a period.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record GetWorkflowSlaReportQuery(DateOnly? From, DateOnly? To) : IQuery<WorkflowSlaReportDto>;
