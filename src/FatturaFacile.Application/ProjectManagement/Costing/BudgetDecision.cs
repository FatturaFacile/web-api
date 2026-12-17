// <copyright file="BudgetDecision.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>What a manager does with a budget.</summary>
public enum BudgetDecision
{
    /// <summary>Freeze the approved budget again.</summary>
    Baseline = 0,

    /// <summary>Approve the draft.</summary>
    Approve = 1,

    /// <summary>Reject the draft.</summary>
    Reject = 2,
}
