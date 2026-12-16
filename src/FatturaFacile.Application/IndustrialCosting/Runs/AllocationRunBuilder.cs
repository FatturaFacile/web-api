// <copyright file="AllocationRunBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Allocation;
using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Collects the costs and keys of a period and allocates them.</summary>
/// <param name="centers">The centers.</param>
/// <param name="cells">The driver matrix.</param>
/// <param name="ledger">The ledger costs.</param>
public sealed class AllocationRunBuilder(IRepository<IndustrialCostCenter> centers, IRepository<DriverMatrixCell> cells, LedgerCostReader ledger)
{
    /// <summary>Makes the result row of a center.</summary>
    /// <param name="runId">The run.</param>
    /// <param name="input">The center.</param>
    /// <param name="cascade">The allocation.</param>
    /// <returns>The row.</returns>
    public static CostCenterPeriodResult ResultOf(Guid runId, CenterInput input, CascadeResult cascade)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(cascade);
        var center = input.Center;
        var net = cascade.Net[center.Id];
        var variances = string.Equals(center.Category, CostCenterCategories.ProductionDirect, StringComparison.Ordinal)
            ? VarianceCalculator.Decompose(net, input.ActualHours, input.StandardHours, center.CapacityNormalHours, center.StandardHourlyRate, center.FixedCostPool)
            : new Variances(0m, 0m, 0m, 0m);
        return new CostCenterPeriodResult
        {
            RunId = runId,
            CostCenterId = center.Id,
            PrimaryFixedCosts = center.FixedCostPool,
            PrimaryVariableCosts = input.Variable,
            KalkulatorischeCosts = input.Imputed.Total,
            SecondaryReceivedCosts = cascade.Received[center.Id],
            SecondaryCededCosts = cascade.Ceded[center.Id],
            TotalAllocatedCost = net,
            ActualHours = input.ActualHours,
            StandardHoursAllowed = input.StandardHours,
            CapacityNormalHours = center.CapacityNormalHours,
            ActualHourlyRate = variances.ActualRate,
            StandardHourlyRate = center.StandardHourlyRate,
            PriceVariance = variances.Price,
            EfficiencyVariance = variances.Efficiency,
            VolumeAbsorptionVariance = variances.Volume,
        };
    }

    /// <summary>Gets what every active center brings into the run.</summary>
    /// <param name="run">The run.</param>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The inputs in waterfall order.</returns>
    public Task<IReadOnlyList<CenterInput>> InputsAsync(IndustrialAllocationRun run, ExecuteAllocationRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(request);
        return CollectAsync(run, request, cancellationToken);
    }

    /// <summary>Allocates the service costs; a fixed percentage wins over the driver volume.</summary>
    /// <param name="run">The run.</param>
    /// <param name="inputs">The centers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allocation.</returns>
    public Task<CascadeResult> AllocateAsync(IndustrialAllocationRun run, IReadOnlyList<CenterInput> inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(inputs);
        return SpreadAsync(run, inputs, cancellationToken);
    }

    private async Task<IReadOnlyList<CenterInput>> CollectAsync(IndustrialAllocationRun run, ExecuteAllocationRunCommand request, CancellationToken cancellationToken)
    {
        var active = (await centers.ListAsync(c => c.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderBy(c => c.AllocationOrder)
            .ThenBy(c => c.Code, StringComparer.Ordinal)
            .ToList();
        if (!active.Exists(c => string.Equals(c.Category, CostCenterCategories.ProductionDirect, StringComparison.Ordinal)))
        {
            throw IndustrialCostingErrors.NoProductionCenter();
        }

        var inputs = new List<CenterInput>(active.Count);
        foreach (var center in active)
        {
            decimal? actual = null;
            if ((request.CollectFromErp.Value ?? true) && !string.IsNullOrEmpty(center.GlAccountPrefix))
            {
                actual = await ledger.NetDebitAsync(center.GlAccountPrefix, run.PeriodYear, run.PeriodMonth, cancellationToken).ConfigureAwait(false);
            }

            var hours = request.Hours.LastOrDefault(h => h.CostCenterId.Value == center.Id);
            var actualHours = hours?.ActualHours.Value ?? 0m;
            inputs.Add(new CenterInput(
                center,
                actual ?? center.VariableCostPool,
                CostingMethodology.Imputed(run.AccountingStandard, center),
                actualHours,
                hours?.StandardHoursAllowed.Value ?? actualHours));
        }

        return inputs;
    }

    private async Task<CascadeResult> SpreadAsync(IndustrialAllocationRun run, IReadOnlyList<CenterInput> inputs, CancellationToken cancellationToken)
    {
        var year = run.PeriodYear;
        var month = run.PeriodMonth;
        var weights = (await cells.ListAsync(c => c.PeriodYear == year && c.PeriodMonth == month, cancellationToken).ConfigureAwait(false))
            .GroupBy(c => (c.SourceCostCenterId, c.TargetCostCenterId))
            .ToDictionary(g => g.Key, g => g.Sum(c => c.AllocationPercentage ?? c.DriverQuantity));
        var cascade = inputs.Select(i => new CascadeCenter(i.Center.Id, i.Center.Category, i.Center.AllocationOrder, i.Primary)).ToList();
        return string.Equals(run.AllocationMethod, AllocationMethods.ReciprocalMatrix, StringComparison.Ordinal)
            ? CascadeAllocator.Reciprocal(cascade, weights)
            : CascadeAllocator.StepDown(cascade, weights);
    }
}
