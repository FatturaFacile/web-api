// <copyright file="AgentCommissionCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.WithholdingRecipients;
using Parameters = FatturaFacile.Application.WithholdingRecipients.WithholdingRecipientParameters;

namespace FatturaFacile.Application.WithholdingRecipients.Calculation;

/// <summary>
/// Commissions of agents (Art. 25-bis D.P.R. 600/1973): 23% on 50% of the commission, or on 20% with the continuous-use declaration.
/// Enasarco is split between agent and company within the yearly ceiling; FIRR accrues on progressive brackets at the company's cost.
/// </summary>
public sealed class AgentCommissionCalculator : ICompensationCalculator
{
    /// <inheritdoc/>
    public string Regime => RecipientRegimes.Agent25Bis;

    /// <inheritdoc/>
    public void Calculate(CompensationInput input, CompensationResult result)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(result);
        var reduced = input.HasReducedWithholdingCertificate;
        result.TaxableBase = CompensationMath.Percent(input.Gross, reduced ? Parameters.AgentReducedBasePercent : Parameters.AgentBasePercent);
        result.FlatRateDeduction = input.Gross - result.TaxableBase;
        result.WithholdingRate = Parameters.AgentWithholdingRate;
        result.Withholding = CompensationMath.Percent(result.TaxableBase, Parameters.AgentWithholdingRate);
        result.NonTaxable = result.FlatRateDeduction;
        result.CuCausal = RecipientRegimes.DefaultCuCausal(Regime, input.EnasarcoMandate);
        result.Notes.Add(reduced ? "agent_reduced_base_20" : "agent_standard_base_50");
        if (!reduced)
        {
            result.Notes.Add("agent_certificate_missing");
        }

        if (input.EnasarcoMandate is { } mandate)
        {
            Enasarco(input, mandate, result);
        }
        else
        {
            result.Warnings.Add("enasarco_mandate_missing");
        }

        if (input.FirrEnabled)
        {
            result.FirrAccrual = CompensationMath.Marginal(input.PriorCompanyIncome + input.Gross, Parameters.FirrBrackets)
                - CompensationMath.Marginal(input.PriorCompanyIncome, Parameters.FirrBrackets);
        }
    }

    private static void Enasarco(CompensationInput input, string mandate, CompensationResult result)
    {
        var ceiling = Parameters.EnasarcoCeiling(mandate);
        var room = Math.Max(0m, ceiling - input.PriorCompanyIncome);
        var total = input.PriorCompanyIncome + input.Gross;
        result.EnasarcoBase = Math.Min(input.Gross, room);
        result.EnasarcoAgent = CompensationMath.Percent(result.EnasarcoBase, Parameters.EnasarcoRate);
        result.EnasarcoCompany = CompensationMath.Percent(result.EnasarcoBase, Parameters.EnasarcoRate);
        result.Thresholds.Add(CompensationThreshold.Of("enasarco_ceiling", Math.Min(total, ceiling), ceiling));
        if (total > ceiling)
        {
            result.Warnings.Add("enasarco_ceiling_reached");
        }
    }
}
