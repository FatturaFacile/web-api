// <copyright file="FiscalParameterCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The codes of the fiscal parameters the engine reads (Enasarco, FIRR, withholding tax and VAT).
/// </summary>
public static class FiscalParameterCodes
{
    /// <summary>Longest stored code.</summary>
    public const int MaxLength = 60;

    /// <summary>The Enasarco contribution of the agent, in percent.</summary>
    public const string EnasarcoAgentRate = "enasarco_agent_rate";

    /// <summary>The Enasarco contribution of the company, in percent.</summary>
    public const string EnasarcoCompanyRate = "enasarco_company_rate";

    /// <summary>The yearly ceiling of the commissions subject to Enasarco.</summary>
    public const string EnasarcoMassimale = "enasarco_massimale";

    /// <summary>The yearly floor of the Enasarco contributions.</summary>
    public const string EnasarcoMinimale = "enasarco_minimale";

    /// <summary>The progressive FIRR brackets (payload).</summary>
    public const string FirrBrackets = "firr_brackets";

    /// <summary>The withholding tax rate, in percent.</summary>
    public const string WithholdingRate = "withholding_rate";

    /// <summary>The share of the commission subject to withholding for an agent with an organization, in percent.</summary>
    public const string WithholdingBaseWithOrganization = "withholding_base_with_organization";

    /// <summary>The share of the commission subject to withholding for an agent without an organization, in percent.</summary>
    public const string WithholdingBaseWithoutOrganization = "withholding_base_without_organization";

    /// <summary>The VAT rate, in percent.</summary>
    public const string VatRate = "vat_rate";

    /// <summary>Gets every code a tenant may override.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        EnasarcoAgentRate,
        EnasarcoCompanyRate,
        EnasarcoMassimale,
        EnasarcoMinimale,
        FirrBrackets,
        WithholdingRate,
        WithholdingBaseWithOrganization,
        WithholdingBaseWithoutOrganization,
        VatRate,
    ];
}
