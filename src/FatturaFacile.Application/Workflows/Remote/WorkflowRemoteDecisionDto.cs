// <copyright file="WorkflowRemoteDecisionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Remote;

/// <summary>The decision taken through a link.</summary>
/// <param name="StepId">The step.</param>
/// <param name="Status">The status of the step.</param>
public sealed record WorkflowRemoteDecisionDto(Guid StepId, string Status);
