// <copyright file="EnasarcoOverviewRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Enasarco;

/// <summary>
/// The yearly Enasarco and FIRR position of an agent: the base against the ceiling (massimale), the contributions against the
/// floor (minimale) and the FIRR accrued so far.
/// </summary>
/// <param name="AgentProfileId">The agent profile.</param>
/// <param name="AgentName">The name of the sales representative of the agent.</param>
/// <param name="Mandate">The Enasarco mandate of the agent.</param>
/// <param name="Year">The year.</param>
/// <param name="CommissionYtd">The commission settled so far, as text with two decimals.</param>
/// <param name="EnasarcoBaseYtd">The commissions subject to Enasarco so far, as text with two decimals.</param>
/// <param name="EnasarcoAgentYtd">The contribution of the agent so far, as text with two decimals.</param>
/// <param name="EnasarcoCompanyYtd">The contribution of the company so far, as text with two decimals.</param>
/// <param name="Massimale">The yearly ceiling, as text with two decimals; empty when no parameter applies.</param>
/// <param name="MassimaleRemaining">What is left under the ceiling, as text with two decimals.</param>
/// <param name="MassimaleReached">Whether the base reached the ceiling.</param>
/// <param name="Minimale">The yearly floor, as text with two decimals; empty when no parameter applies.</param>
/// <param name="MinimaleReached">Whether the contributions reached the floor.</param>
/// <param name="MinimaleShortfall">What is missing to the floor, as text with two decimals.</param>
/// <param name="FirrYtd">The FIRR accrued so far, as text with two decimals.</param>
/// <param name="FirrEnabled">Whether the FIRR is accrued for the agent.</param>
public sealed record EnasarcoOverviewRowDto(
    Guid AgentProfileId,
    string? AgentName,
    string Mandate,
    int Year,
    string CommissionYtd,
    string EnasarcoBaseYtd,
    string EnasarcoAgentYtd,
    string EnasarcoCompanyYtd,
    string? Massimale,
    string? MassimaleRemaining,
    bool MassimaleReached,
    string? Minimale,
    bool MinimaleReached,
    string? MinimaleShortfall,
    string FirrYtd,
    bool FirrEnabled);
