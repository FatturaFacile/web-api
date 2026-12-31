// <copyright file="ExportWorkflowSlaReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Reports;

/// <summary>The SLA report as a file.</summary>
/// <param name="Format">"xlsx" or "pdf".</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record ExportWorkflowSlaReportQuery(string? Format, DateOnly? From, DateOnly? To) : IQuery<WorkflowFileDto>;
