// <copyright file="AgentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// An agent profile with its sales representative and its parent.
/// </summary>
/// <param name="Id">The profile.</param>
/// <param name="SalesRepresentativeId">The sales representative.</param>
/// <param name="Representative">The sales representative, when it still exists.</param>
/// <param name="AgentType">The contractual type.</param>
/// <param name="FiscalRegime">The fiscal regime.</param>
/// <param name="EnasarcoMandate">The Enasarco mandate.</param>
/// <param name="ParentAgentProfileId">The profile of the parent agent.</param>
/// <param name="ParentName">The name of the parent agent.</param>
/// <param name="ParentSplitMode">How the parent is paid.</param>
/// <param name="ParentSplitValue">The rate or share of the parent, as text with four decimals.</param>
/// <param name="AccrualBasis">When the commissions accrue.</param>
/// <param name="DefaultRate">The rate used when no rule matches, as text with four decimals.</param>
/// <param name="SettlementChannel">How the commissions are paid.</param>
/// <param name="HasOwnOrganization">Whether the agent has an own organization.</param>
/// <param name="VatApplies">Whether VAT applies.</param>
/// <param name="FirrEnabled">Whether the FIRR provision is accrued.</param>
/// <param name="EnasarcoRegistrationNumber">The Enasarco registration number.</param>
/// <param name="TaxCode">The tax code.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="ContractStart">The first day of the contract.</param>
/// <param name="ContractEnd">The last day of the contract.</param>
/// <param name="Notes">The notes.</param>
/// <param name="IsActive">Whether the agent is active.</param>
public sealed record AgentDto(
    Guid Id,
    Guid SalesRepresentativeId,
    AgentRepresentativeDto? Representative,
    string AgentType,
    string FiscalRegime,
    string? EnasarcoMandate,
    Guid? ParentAgentProfileId,
    string? ParentName,
    string? ParentSplitMode,
    string? ParentSplitValue,
    string AccrualBasis,
    string? DefaultRate,
    string SettlementChannel,
    bool HasOwnOrganization,
    bool VatApplies,
    bool FirrEnabled,
    string? EnasarcoRegistrationNumber,
    string? TaxCode,
    string? VatNumber,
    DateOnly? ContractStart,
    DateOnly? ContractEnd,
    string? Notes,
    bool IsActive)
{
    /// <summary>Builds the answer for a profile.</summary>
    /// <param name="profile">The profile.</param>
    /// <param name="representative">The sales representative, when it exists.</param>
    /// <param name="parentName">The name of the parent agent, when there is one.</param>
    /// <returns>The answer.</returns>
    public static AgentDto From(AgentProfile profile, AgentRepresentativeDto? representative, string? parentName)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return new AgentDto(
            profile.Id,
            profile.SalesRepresentativeId,
            representative,
            profile.AgentType,
            profile.FiscalRegime,
            profile.EnasarcoMandate,
            profile.ParentAgentProfileId,
            parentName,
            profile.ParentSplitMode,
            DecimalText.FormatOrNull(profile.ParentSplitValue, DecimalText.RateScale),
            profile.AccrualBasis,
            DecimalText.FormatOrNull(profile.DefaultRate, DecimalText.RateScale),
            profile.SettlementChannel,
            profile.HasOwnOrganization,
            profile.VatApplies,
            profile.FirrEnabled,
            profile.EnasarcoRegistrationNumber,
            profile.TaxCode,
            profile.VatNumber,
            profile.ContractStart,
            profile.ContractEnd,
            profile.Notes,
            profile.IsActive);
    }
}
