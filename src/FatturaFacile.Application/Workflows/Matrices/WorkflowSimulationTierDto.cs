// <copyright file="WorkflowSimulationTierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>An approver tier of a simulation.</summary>
/// <param name="TierLevel">The level.</param>
/// <param name="ApproverType">The kind of approver.</param>
/// <param name="ApproverValue">The approver.</param>
/// <param name="ApprovalType">The voting rule.</param>
public sealed record WorkflowSimulationTierDto(int TierLevel, string ApproverType, string ApproverValue, string ApprovalType);
