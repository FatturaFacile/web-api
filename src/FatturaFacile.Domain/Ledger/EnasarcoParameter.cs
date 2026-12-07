// <copyright file="EnasarcoParameter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The ENASARCO contribution parameters of a year and an agent type (table "enasarco_parameters", Laravel "EnasarcoParameter"): the
/// contribution rate, the share the agent bears, the annual ceiling of the commissions and the minimum contribution.
/// </summary>
/// <param name="year">The year the parameters apply to.</param>
/// <param name="agentType">The agent type (see <see cref="EnasarcoAgentTypes"/>).</param>
public sealed class EnasarcoParameter(int year, string agentType) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the agent type.
    /// </summary>
    public const int AgentTypeMaxLength = 30;

    /// <summary>
    /// The maximum length of the source of the figures.
    /// </summary>
    public const int SourceMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the year the parameters apply to.
    /// </summary>
    public int Year { get; } = year;

    /// <summary>
    /// Gets the agent type.
    /// </summary>
    public string AgentType { get; } = EnasarcoAgentTypes.IsValid(agentType)
        ? agentType
        : throw new ArgumentException("The agent type is not supported.", nameof(agentType));

    /// <summary>
    /// Gets the contribution rate in percent.
    /// </summary>
    public decimal RatePercent { get; private set; }

    /// <summary>
    /// Gets the share of the contribution the agent bears, in percent.
    /// </summary>
    public decimal AgentSharePercent { get; private set; }

    /// <summary>
    /// Gets the annual ceiling of the commissions that are subject to the contribution.
    /// </summary>
    public decimal AnnualCeiling { get; private set; }

    /// <summary>
    /// Gets the minimum annual contribution.
    /// </summary>
    public decimal MinimumContribution { get; private set; }

    /// <summary>
    /// Gets where the figures come from (such as the circular of the foundation).
    /// </summary>
    public string Source { get; private set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the figures of the parameters.
    /// </summary>
    /// <param name="ratePercent">The contribution rate in percent.</param>
    /// <param name="agentSharePercent">The share the agent bears, in percent.</param>
    /// <param name="annualCeiling">The annual ceiling of the commissions.</param>
    /// <param name="minimumContribution">The minimum annual contribution.</param>
    /// <param name="source">Where the figures come from.</param>
    public void Apply(decimal ratePercent, decimal agentSharePercent, decimal annualCeiling, decimal minimumContribution, string source)
    {
        RatePercent = ratePercent;
        AgentSharePercent = agentSharePercent;
        AnnualCeiling = annualCeiling;
        MinimumContribution = minimumContribution;
        Source = CatalogText.Required(source, SourceMaxLength, nameof(source));
    }
}
