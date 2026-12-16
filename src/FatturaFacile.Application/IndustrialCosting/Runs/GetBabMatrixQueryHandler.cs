// <copyright file="GetBabMatrixQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Handles <see cref="GetBabMatrixQuery"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetBabMatrixQueryHandler(IRepository<IndustrialAllocationRun> runs, AllocationRunPresenter presenter)
    : IRequestHandler<GetBabMatrixQuery, BabMatrixDto>
{
    private static readonly (string Key, Func<PeriodResultDto, decimal> Value)[] Tiers =
    [
        ("primary_fixed", r => r.PrimaryFixedCosts),
        ("primary_variable", r => r.PrimaryVariableCosts),
        ("kalkulatorische", r => r.KalkulatorischeCosts),
        ("secondary_received", r => r.SecondaryReceivedCosts),
        ("secondary_ceded", r => -r.SecondaryCededCosts),
        ("total", r => r.TotalAllocatedCost),
        ("actual_hours", r => r.ActualHours),
        ("standard_hours", r => r.StandardHoursAllowed),
        ("normal_hours", r => r.CapacityNormalHours),
        ("actual_rate", r => r.ActualHourlyRate),
        ("standard_rate", r => r.StandardHourlyRate),
    ];

    /// <inheritdoc/>
    public Task<BabMatrixDto> Handle(GetBabMatrixQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BabMatrixDto> HandleCoreAsync(GetBabMatrixQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw IndustrialCostingErrors.RunNotFound();
        var view = await presenter.PresentAsync(run, cancellationToken).ConfigureAwait(false);
        var results = view.Results!;
        return new BabMatrixDto(
            view,
            [.. results.Select(r => new BabColumnDto(r.CostCenterId, r.CostCenter!.Code, r.CostCenter.Name, r.CostCenter.Category))],
            [.. Tiers.Select(t => new BabRowDto(t.Key, results.ToDictionary(r => r.CostCenterId.ToString(), t.Value, StringComparer.Ordinal)))],
            view.StepDownAllocations?.Transfers ?? []);
    }
}
