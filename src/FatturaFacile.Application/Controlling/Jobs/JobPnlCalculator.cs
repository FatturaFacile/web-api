// <copyright file="JobPnlCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Computes the profit and loss of a job from its postings.</summary>
public static class JobPnlCalculator
{
    /// <summary>Computes the profit and loss.</summary>
    /// <param name="job">The job.</param>
    /// <param name="postings">The postings of the job.</param>
    /// <returns>The profit and loss.</returns>
    public static JobPnlDto Compute(ControllingJob job, IEnumerable<JobPosting> postings)
    {
        ArgumentNullException.ThrowIfNull(job);
        ArgumentNullException.ThrowIfNull(postings);
        var revenue = 0m;
        var material = 0m;
        var labor = 0m;
        var other = 0m;
        var overhead = 0m;
        var hours = 0m;
        foreach (var posting in postings)
        {
            if (string.Equals(posting.SourceType, ControllingContract.AllocationSource, StringComparison.Ordinal))
            {
                overhead += posting.Amount;
                continue;
            }

            switch (posting.NatureType)
            {
                case ControllingContract.RevenueNature:
                    revenue += posting.Amount;
                    break;
                case "direct_material":
                    material += posting.Amount;
                    break;
                case "direct_labor":
                    labor += posting.Amount;
                    hours += posting.Quantity;
                    break;
                default:
                    other += posting.Amount;
                    break;
            }
        }

        var actual = ControllingMath.Amount(material + labor + other + overhead);
        var budget = job.EstimatedCostBudget;
        var contract = job.ContractValue;
        return new JobPnlDto
        {
            JobId = job.Id,
            Code = job.Code,
            Name = job.Name,
            Status = job.Status,
            ContractValue = contract,
            InvoicedToDate = ControllingMath.Amount(revenue),
            OpenToInvoice = ControllingMath.Amount(contract - revenue),
            DirectMaterial = ControllingMath.Amount(material),
            DirectLabor = ControllingMath.Amount(labor),
            OtherDirectCosts = ControllingMath.Amount(other),
            AllocatedOverheads = ControllingMath.Amount(overhead),
            ActualCost = actual,
            EstimatedCostBudget = budget,
            CostConsumedPercent = ControllingMath.Percent(actual, budget),
            OpenCommitments = budget > actual ? ControllingMath.Amount(budget - actual) : 0m,
            LaborHours = ControllingMath.Amount(hours),
            ActualMargin = ControllingMath.Amount(revenue - actual),
            EstimatedMargin = ControllingMath.Amount(contract - budget),
            ProjectedFinalMargin = ControllingMath.Amount(contract - Math.Max(actual, budget)),
            CompletionPercent = ControllingMath.Percent(Math.Min(actual, budget), budget),
        };
    }
}
