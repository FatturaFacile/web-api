// <copyright file="FiscalFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// What a settlement changes: the contributions, FIRR, withholding and VAT of the delta, and the new cumulative figures of the
/// year (the array returned by the Laravel "FiscalEngine::settle").
/// </summary>
public sealed record FiscalFigures
{
    /// <summary>Gets the Enasarco mandate of the agent.</summary>
    public required string Mandate { get; init; }

    /// <summary>Gets a value indicating whether the agent is under the Italian regime, so that Enasarco and FIRR apply.</summary>
    public required bool AppliesEnasarco { get; init; }

    /// <summary>Gets the commission subject to Enasarco in this settlement.</summary>
    public decimal EnasarcoBase { get; init; }

    /// <summary>Gets the Enasarco contribution of the agent in this settlement.</summary>
    public decimal EnasarcoAgent { get; init; }

    /// <summary>Gets the Enasarco contribution of the company in this settlement.</summary>
    public decimal EnasarcoCompany { get; init; }

    /// <summary>Gets the FIRR accrued in this settlement.</summary>
    public decimal Firr { get; init; }

    /// <summary>Gets the base of the withholding tax.</summary>
    public decimal WithholdingBase { get; init; }

    /// <summary>Gets the withholding tax.</summary>
    public decimal Withholding { get; init; }

    /// <summary>Gets the VAT.</summary>
    public decimal Vat { get; init; }

    /// <summary>Gets the yearly Enasarco ceiling, when it applies.</summary>
    public decimal? Massimale { get; init; }

    /// <summary>Gets the yearly Enasarco floor, when it applies.</summary>
    public decimal? Minimale { get; init; }

    /// <summary>Gets a value indicating whether the ceiling was reached.</summary>
    public bool MassimaleReached { get; init; }

    /// <summary>Gets a value indicating whether the floor was reached.</summary>
    public bool MinimaleReached { get; init; }

    /// <summary>Gets what is missing to the floor.</summary>
    public decimal MinimaleShortfall { get; init; }

    /// <summary>Gets the commission of the year after the settlement.</summary>
    public decimal CommissionYtdAfter { get; init; }

    /// <summary>Gets the Enasarco base of the year after the settlement.</summary>
    public decimal EnasarcoBaseYtdAfter { get; init; }

    /// <summary>Gets the Enasarco contribution of the agent for the year after the settlement.</summary>
    public decimal EnasarcoAgentYtdAfter { get; init; }

    /// <summary>Gets the Enasarco contribution of the company for the year after the settlement.</summary>
    public decimal EnasarcoCompanyYtdAfter { get; init; }

    /// <summary>Gets the FIRR of the year after the settlement.</summary>
    public decimal FirrYtdAfter { get; init; }

    /// <summary>Gets the rate of the Enasarco contribution of the agent, when the Italian regime applies.</summary>
    public decimal? EnasarcoAgentRate { get; init; }

    /// <summary>Gets the rate of the Enasarco contribution of the company, when the Italian regime applies.</summary>
    public decimal? EnasarcoCompanyRate { get; init; }

    /// <summary>Gets the rate of the withholding tax, when the Italian regime applies.</summary>
    public decimal? WithholdingRate { get; init; }

    /// <summary>Gets the VAT rate, when the Italian regime applies and the agent charges VAT.</summary>
    public decimal? VatRate { get; init; }

    /// <summary>Gets the net cash due to the agent: commission plus VAT, less the agent Enasarco share and the withholding.</summary>
    /// <param name="gross">The gross commission of the statement.</param>
    /// <returns>The net payable, rounded to cents.</returns>
    public decimal NetPayable(decimal gross) => CommissionMath.Round(gross + Vat - EnasarcoAgent - Withholding);
}
