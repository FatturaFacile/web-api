// <copyright file="WorkflowInstanceActionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The outcome of closing an instance.</summary>
/// <param name="Success">Always true.</param>
/// <param name="Id">The instance.</param>
/// <param name="Status">The new status.</param>
public sealed record WorkflowInstanceActionDto(bool Success, Guid Id, string Status);
