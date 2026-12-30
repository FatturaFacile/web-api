// <copyright file="WorkflowMatrixFallback.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>Who approves when no tier of any matrix applies.</summary>
/// <param name="ApproverType">The kind of approver.</param>
/// <param name="ApproverValue">The approver.</param>
public sealed record WorkflowMatrixFallback(string ApproverType, string ApproverValue);
