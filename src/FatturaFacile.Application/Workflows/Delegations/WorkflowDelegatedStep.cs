// <copyright file="WorkflowDelegatedStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Delegations;

/// <summary>A pending step the member may decide for somebody else.</summary>
/// <param name="StepId">The step.</param>
/// <param name="InstanceId">The instance.</param>
public sealed record WorkflowDelegatedStep(Guid StepId, Guid InstanceId);
