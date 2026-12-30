// <copyright file="WorkflowApprover.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>Who a step is assigned to: a member, or else any member of a role.</summary>
/// <param name="UserId">The member.</param>
/// <param name="Role">The role.</param>
public sealed record WorkflowApprover(Guid? UserId, string? Role);
