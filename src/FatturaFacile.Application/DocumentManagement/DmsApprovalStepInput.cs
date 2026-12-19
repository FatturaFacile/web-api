// <copyright file="DmsApprovalStepInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A step of the route of an approval template, as sent by the client.</summary>
/// <param name="Name">The name of the step.</param>
/// <param name="ApproverType">Who decides: "user" or "role".</param>
/// <param name="ApproverUserId">The member who decides, for a "user" step.</param>
/// <param name="ApproverRole">The role who decides, for a "role" step.</param>
public sealed record DmsApprovalStepInput(string? Name, string? ApproverType, Guid? ApproverUserId, string? ApproverRole);
