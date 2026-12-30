// <copyright file="OccasionalWorkerCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.WithholdingRecipients;
using Parameters = FatturaFacile.Application.WithholdingRecipients.WithholdingRecipientParameters;

namespace FatturaFacile.Application.WithholdingRecipients.Calculation;

/// <summary>
/// Occasional self-employment: 20% withholding, a EUR 2.00 revenue stamp above EUR 77.47, and INPS Gestione Separata only on the part of
/// the year's income above EUR 5,000, one third to the worker.
/// </summary>
public sealed class OccasionalWorkerCalculator : ICompensationCalculator
{
    /// <inheritdoc/>
    public string Regime => RecipientRegimes.OccasionalWorker;

    /// <inheritdoc/>
    public void Calculate(CompensationInput input, CompensationResult result)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(result);
        result.WithholdingRate = Parameters.OccasionalWithholdingRate;
        result.Withholding = CompensationMath.Percent(input.Gross, Parameters.OccasionalWithholdingRate);
        result.CuCausal = RecipientRegimes.DefaultCuCausal(Regime);
        if (input.Gross > Parameters.StampThreshold)
        {
            result.StampDuty = Parameters.StampAmount;
            result.Notes.Add("revenue_stamp_applied");
        }

        const decimal threshold = Parameters.OccasionalInpsThreshold;
        var before = input.PriorCompanyIncome + input.ThirdPartyIncome;
        var after = before + input.Gross;
        result.InpsBase = Math.Max(0m, after - threshold) - Math.Max(0m, before - threshold);
        if (result.InpsBase > 0m)
        {
            result.InpsTotal = CompensationMath.Percent(result.InpsBase, Parameters.InpsRate(input.PaymentDate.Year));
            result.InpsWorker = CompensationMath.Percent(result.InpsTotal, Parameters.InpsWorkerShare);
            result.InpsCompany = result.InpsTotal - result.InpsWorker;
            result.Warnings.Add("inps_threshold_exceeded");
        }

        result.Thresholds.Add(CompensationThreshold.Of("occasional_5000", Math.Min(after, threshold), threshold));
    }
}
