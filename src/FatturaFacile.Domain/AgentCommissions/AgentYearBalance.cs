// <copyright file="AgentYearBalance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The cumulative commission, Enasarco and FIRR figures of an agent in a calendar year (table "agc_agent_year_balances"). The
/// statements move them; the Enasarco overview reads them.
/// </summary>
/// <param name="agentProfileId">The agent.</param>
/// <param name="year">The calendar year.</param>
public sealed class AgentYearBalance(Guid agentProfileId, int year) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the agent profile.</summary>
    public Guid AgentProfileId { get; } = agentProfileId;

    /// <summary>Gets the calendar year.</summary>
    public int Year { get; } = year;

    /// <summary>Gets or sets the commission settled so far in the year.</summary>
    public decimal CommissionYtd { get; set; }

    /// <summary>Gets or sets the commissions subject to Enasarco so far in the year.</summary>
    public decimal EnasarcoBaseYtd { get; set; }

    /// <summary>Gets or sets the Enasarco contribution of the agent so far in the year.</summary>
    public decimal EnasarcoAgentYtd { get; set; }

    /// <summary>Gets or sets the Enasarco contribution of the company so far in the year.</summary>
    public decimal EnasarcoCompanyYtd { get; set; }

    /// <summary>Gets or sets the FIRR accrued so far in the year.</summary>
    public decimal FirrYtd { get; set; }

    /// <summary>Gets or sets the ceiling applied, when stored.</summary>
    public decimal? Massimale { get; set; }

    /// <summary>Gets or sets the floor applied, when stored.</summary>
    public decimal? Minimale { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
