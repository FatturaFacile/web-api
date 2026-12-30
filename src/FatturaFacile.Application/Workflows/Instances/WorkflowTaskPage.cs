// <copyright file="WorkflowTaskPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>A page of the inbox with its counters.</summary>
/// <param name="Result">The page or the grid values.</param>
/// <param name="PendingCount">All open steps of the caller.</param>
/// <param name="SlaBreachedCount">The open steps past their due time.</param>
/// <param name="EscalatedCount">The escalated open steps.</param>
public sealed record WorkflowTaskPage(GridResult<WorkflowTaskDto> Result, int PendingCount, int SlaBreachedCount, int EscalatedCount);
