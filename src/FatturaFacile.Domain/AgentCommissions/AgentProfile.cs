// <copyright file="AgentProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The contract conditions of an agent: the commercial profile on top of a sales representative (table
/// "agc_agent_profiles"). The profiles of the module "agent-commissions" and the sales representatives of the invoicing
/// module share the representative row; the commission statements of the invoicing module do not use the profile.
/// </summary>
public sealed class AgentProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest registration number.</summary>
    public const int RegistrationNumberMaxLength = 40;

    /// <summary>Longest tax code or VAT number.</summary>
    public const int FiscalCodeMaxLength = 32;

    /// <summary>Longest note.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="AgentProfile"/> class.
    /// </summary>
    /// <param name="salesRepresentativeId">The sales representative the profile belongs to.</param>
    /// <param name="agentType">The contractual type.</param>
    /// <param name="fiscalRegime">The fiscal regime.</param>
    public AgentProfile(Guid salesRepresentativeId, string agentType, string fiscalRegime)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(agentType);
        ArgumentException.ThrowIfNullOrWhiteSpace(fiscalRegime);
        SalesRepresentativeId = salesRepresentativeId;
        AgentType = agentType;
        FiscalRegime = fiscalRegime;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the sales representative of the profile.</summary>
    public Guid SalesRepresentativeId { get; }

    /// <summary>Gets or sets the contractual type, one of <see cref="AgentTypes"/>.</summary>
    public string AgentType { get; set; }

    /// <summary>Gets or sets the fiscal regime, one of <see cref="FiscalRegimes"/>.</summary>
    public string FiscalRegime { get; set; }

    /// <summary>Gets or sets the Enasarco mandate, one of <see cref="EnasarcoMandates"/>.</summary>
    public string? EnasarcoMandate { get; set; }

    /// <summary>Gets or sets the profile of the parent agent of a sub-agent.</summary>
    public Guid? ParentAgentProfileId { get; set; }

    /// <summary>Gets or sets how the parent is paid, one of <see cref="SplitModes"/>.</summary>
    public string? ParentSplitMode { get; set; }

    /// <summary>Gets or sets the rate or the share, in percent, of the parent.</summary>
    public decimal? ParentSplitValue { get; set; }

    /// <summary>Gets or sets when the commissions accrue, one of <see cref="AccrualBases"/>.</summary>
    public string AccrualBasis { get; set; } = AccrualBases.Invoiced;

    /// <summary>Gets or sets the rate, in percent, used when no rule matches.</summary>
    public decimal? DefaultRate { get; set; }

    /// <summary>Gets or sets how the commissions are paid, one of <see cref="SettlementChannels"/>.</summary>
    public string SettlementChannel { get; set; } = SettlementChannels.Invoice;

    /// <summary>Gets or sets a value indicating whether the agent works with an own organization.</summary>
    public bool HasOwnOrganization { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether VAT applies to the commissions.</summary>
    public bool VatApplies { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the FIRR provision is accrued.</summary>
    public bool FirrEnabled { get; set; } = true;

    /// <summary>Gets or sets the Enasarco registration number.</summary>
    public string? EnasarcoRegistrationNumber { get; set; }

    /// <summary>Gets or sets the tax code.</summary>
    public string? TaxCode { get; set; }

    /// <summary>Gets or sets the VAT number.</summary>
    public string? VatNumber { get; set; }

    /// <summary>Gets or sets the first day of the contract.</summary>
    public DateOnly? ContractStart { get; set; }

    /// <summary>Gets or sets the last day of the contract.</summary>
    public DateOnly? ContractEnd { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets a value indicating whether the agent is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
