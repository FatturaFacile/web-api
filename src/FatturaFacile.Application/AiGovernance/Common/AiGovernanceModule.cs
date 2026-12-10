// <copyright file="AiGovernanceModule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Common;

/// <summary>
/// The access modules of the AI governance (Laravel "config/permissions.php"): owners and administrators, or a member (the data
/// protection officer) granted "ai_governance.*", work the register, the budgets and the policy; every member decides on the own
/// AI processing through the self service module.
/// </summary>
public static class AiGovernanceModule
{
    /// <summary>The governance: the register, the FinOps dashboard, the budgets, the human review and the policy.</summary>
    public const string Name = "ai_governance";

    /// <summary>The self service of every member: the own opt-out and the sandbox.</summary>
    public const string SelfService = "ai_governance_self";
}
