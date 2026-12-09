// <copyright file="AgentCommissionsModule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Common;

/// <summary>
/// The access modules of the agent commissions. The PHP policy has three abilities; the module gate (which also evaluates the
/// deny rules and the read-only role) is checked first and the pseudo modules below add the ability of the policy.
/// </summary>
public static class AgentCommissionsModule
{
    /// <summary>The module of the whole family: reading and the maintenance of the conditions, the rules and the zones.</summary>
    public const string Name = "agent_commissions";

    /// <summary>
    /// The policy ability "viewAny": owners, administrators, accountants (also read-only) and sales managers, or the grants
    /// "agent_commissions.read", "agent_commissions.write" and "agent_commissions.*". The grant "agent_commissions.settle" alone does not read.
    /// </summary>
    public const string View = "agent_commissions_view";

    /// <summary>
    /// The policy ability "manage" (conditions, rules, zones and the ledger synchronisation): owners, administrators, accountants
    /// and sales managers, or the grants "agent_commissions.write" and "agent_commissions.*". The grant "agent_commissions.settle" alone does not maintain.
    /// </summary>
    public const string Manage = "agent_commissions_manage";

    /// <summary>
    /// The policy ability "settle" (statements, fiscal parameters and compliance exports): owners, administrators and accountants,
    /// or the grants "agent_commissions.settle" and "agent_commissions.*". Sales managers set conditions but never release the money.
    /// </summary>
    public const string Settle = "agent_commissions_settle";
}
