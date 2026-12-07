// <copyright file="EnasarcoParameterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// The ENASARCO parameters of a year and an agent type as the API returns them: the figures are fixed-decimal texts.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Year">The year.</param>
/// <param name="AgentType">The agent type.</param>
/// <param name="RatePercent">The contribution rate in percent.</param>
/// <param name="AgentSharePercent">The share of the agent in percent.</param>
/// <param name="AnnualCeiling">The annual ceiling of the commissions.</param>
/// <param name="MinimumContribution">The minimum annual contribution.</param>
/// <param name="Source">Where the figures come from.</param>
public sealed record EnasarcoParameterDto(
    Guid Id,
    int Year,
    string AgentType,
    string RatePercent,
    string AgentSharePercent,
    string AnnualCeiling,
    string MinimumContribution,
    string Source)
{
    /// <summary>
    /// Builds the DTO of a parameter row.
    /// </summary>
    /// <param name="parameter">The parameters.</param>
    /// <returns>The DTO.</returns>
    public static EnasarcoParameterDto From(EnasarcoParameter parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);
        return new EnasarcoParameterDto(
            parameter.Id,
            parameter.Year,
            parameter.AgentType,
            VatSettlementDto.Two(parameter.RatePercent),
            VatSettlementDto.Two(parameter.AgentSharePercent),
            VatSettlementDto.Two(parameter.AnnualCeiling),
            VatSettlementDto.Two(parameter.MinimumContribution),
            parameter.Source);
    }
}
