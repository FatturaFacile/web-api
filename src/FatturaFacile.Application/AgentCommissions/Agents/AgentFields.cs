// <copyright file="AgentFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// The fields of an agent profile as received; a field that is not sent keeps its value.
/// </summary>
public abstract record AgentFields
{
    /// <summary>Gets the sales representative, accepted only on creation.</summary>
    public Optional<Guid?> SalesRepresentativeId { get; init; }

    /// <summary>Gets the contractual type.</summary>
    public Optional<string?> AgentType { get; init; }

    /// <summary>Gets the fiscal regime.</summary>
    public Optional<string?> FiscalRegime { get; init; }

    /// <summary>Gets the Enasarco mandate.</summary>
    public Optional<string?> EnasarcoMandate { get; init; }

    /// <summary>Gets the profile of the parent agent.</summary>
    public Optional<Guid?> ParentAgentProfileId { get; init; }

    /// <summary>Gets how the parent is paid.</summary>
    public Optional<string?> ParentSplitMode { get; init; }

    /// <summary>Gets the rate or share of the parent.</summary>
    public Optional<decimal?> ParentSplitValue { get; init; }

    /// <summary>Gets when the commissions accrue.</summary>
    public Optional<string?> AccrualBasis { get; init; }

    /// <summary>Gets the rate used when no rule matches.</summary>
    public Optional<decimal?> DefaultRate { get; init; }

    /// <summary>Gets how the commissions are paid.</summary>
    public Optional<string?> SettlementChannel { get; init; }

    /// <summary>Gets whether the agent has an own organization.</summary>
    public Optional<bool?> HasOwnOrganization { get; init; }

    /// <summary>Gets whether VAT applies.</summary>
    public Optional<bool?> VatApplies { get; init; }

    /// <summary>Gets whether the FIRR provision is accrued.</summary>
    public Optional<bool?> FirrEnabled { get; init; }

    /// <summary>Gets the Enasarco registration number.</summary>
    public Optional<string?> EnasarcoRegistrationNumber { get; init; }

    /// <summary>Gets the tax code.</summary>
    public Optional<string?> TaxCode { get; init; }

    /// <summary>Gets the VAT number.</summary>
    public Optional<string?> VatNumber { get; init; }

    /// <summary>Gets the first day of the contract.</summary>
    public Optional<DateOnly?> ContractStart { get; init; }

    /// <summary>Gets the last day of the contract.</summary>
    public Optional<DateOnly?> ContractEnd { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets whether the agent is active.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Copies the sent fields, the sales representative excluded, on a profile.</summary>
    /// <param name="profile">The profile.</param>
    public void ApplyTo(AgentProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        profile.AgentType = AgentType.Value ?? profile.AgentType;
        profile.FiscalRegime = FiscalRegime.Value ?? profile.FiscalRegime;
        profile.AccrualBasis = AccrualBasis.Value ?? profile.AccrualBasis;
        profile.SettlementChannel = SettlementChannel.Value ?? profile.SettlementChannel;
        profile.HasOwnOrganization = HasOwnOrganization.Value ?? profile.HasOwnOrganization;
        profile.VatApplies = VatApplies.Value ?? profile.VatApplies;
        profile.FirrEnabled = FirrEnabled.Value ?? profile.FirrEnabled;
        profile.IsActive = IsActive.Value ?? profile.IsActive;
        profile.EnasarcoMandate = EnasarcoMandate.HasValue ? EnasarcoMandate.Value : profile.EnasarcoMandate;
        profile.ParentAgentProfileId = ParentAgentProfileId.HasValue ? ParentAgentProfileId.Value : profile.ParentAgentProfileId;
        profile.ParentSplitMode = ParentSplitMode.HasValue ? ParentSplitMode.Value : profile.ParentSplitMode;
        profile.ParentSplitValue = ParentSplitValue.HasValue ? Round(ParentSplitValue.Value) : profile.ParentSplitValue;
        profile.DefaultRate = DefaultRate.HasValue ? Round(DefaultRate.Value) : profile.DefaultRate;
        profile.EnasarcoRegistrationNumber = EnasarcoRegistrationNumber.HasValue ? EnasarcoRegistrationNumber.Value : profile.EnasarcoRegistrationNumber;
        profile.TaxCode = TaxCode.HasValue ? TaxCode.Value : profile.TaxCode;
        profile.VatNumber = VatNumber.HasValue ? VatNumber.Value : profile.VatNumber;
        profile.ContractStart = ContractStart.HasValue ? ContractStart.Value : profile.ContractStart;
        profile.ContractEnd = ContractEnd.HasValue ? ContractEnd.Value : profile.ContractEnd;
        profile.Notes = Notes.HasValue ? Notes.Value : profile.Notes;
    }

    private static decimal? Round(decimal? value) => value is null ? null : Math.Round(value.Value, 4, MidpointRounding.AwayFromZero);
}
