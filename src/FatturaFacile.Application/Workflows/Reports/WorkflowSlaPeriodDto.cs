// <copyright file="WorkflowSlaPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Reports;

/// <summary>The period of a report, both days included.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record WorkflowSlaPeriodDto(DateOnly From, DateOnly To);
