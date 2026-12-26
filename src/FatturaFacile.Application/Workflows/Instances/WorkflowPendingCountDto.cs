// <copyright file="WorkflowPendingCountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The counters of the header badge.</summary>
/// <param name="PendingCount">The open steps of the caller.</param>
/// <param name="OverdueCount">The open steps past their due time.</param>
public sealed record WorkflowPendingCountDto(int PendingCount, int OverdueCount);
