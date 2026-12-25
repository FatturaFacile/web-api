// <copyright file="AvsContribution.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Parameters = FatturaFacile.Application.WithholdingRecipients.WithholdingRecipientParameters;

namespace FatturaFacile.Application.WithholdingRecipients.Calculation;

/// <summary>
/// AVS / AI / IPG on a minor wage (Art. 85 OAVS): exempt within CHF 2,300 a year, unless the work is cultural. Once the yearly total
/// passes the limit the contributions are due on the whole wage, so the earlier payments are caught up.
/// </summary>
public static class AvsContribution
{
    /// <summary>Applies the contribution.</summary>
    /// <param name="input">The facts.</param>
    /// <param name="result">The result to fill.</param>
    public static void Apply(CompensationInput input, CompensationResult result)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(result);
        const decimal limit = Parameters.SwissDeMinimis;
        var total = input.PriorCompanyIncome + input.Gross;
        var contributionBase = 0m;
        if (input.CulturalSector)
        {
            contributionBase = input.Gross;
            result.Notes.Add("avs_cultural_sector_from_first_franc");
        }
        else if (total > limit)
        {
            contributionBase = Math.Max(0m, total - input.PriorAvsBase);
            result.Warnings.Add("avs_de_minimis_exceeded");
        }
        else
        {
            result.Notes.Add("avs_de_minimis_exempt");
        }

        result.AvsBase = contributionBase;
        var contribution = CompensationMath.Percent(contributionBase, Parameters.SwissAvsRate);
        result.AvsEmployee = CompensationMath.Percent(contribution, 50m);
        result.AvsEmployer = contribution - result.AvsEmployee;
        result.NonTaxable = input.Gross - Math.Min(input.Gross, contributionBase);
        result.Thresholds.Add(CompensationThreshold.Of("avs_2300", Math.Min(total, limit), limit));
    }
}
