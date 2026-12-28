// <copyright file="WorkflowSimulationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>What would happen to a document.</summary>
/// <param name="Matrix">The winning matrix.</param>
/// <param name="UsedDefault">Whether the default matrix won.</param>
/// <param name="UsedFallback">Whether the fallback approver was used.</param>
/// <param name="AutoApproved">Whether the document would be approved by itself.</param>
/// <param name="Blocked">Whether nobody could approve it.</param>
/// <param name="Tiers">The approvers.</param>
public sealed record WorkflowSimulationDto(
    WorkflowSimulationMatrixDto? Matrix,
    bool UsedDefault,
    bool UsedFallback,
    bool AutoApproved,
    bool Blocked,
    IReadOnlyList<WorkflowSimulationTierDto> Tiers);
