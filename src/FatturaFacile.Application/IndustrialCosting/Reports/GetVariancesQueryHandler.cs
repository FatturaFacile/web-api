// <copyright file="GetVariancesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Runs;
using FatturaFacile.Domain.IndustrialCosting;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Reports;

/// <summary>Handles <see cref="GetVariancesQuery"/>.</summary>
/// <param name="finder">The run finder.</param>
/// <param name="presenter">The presenter of the run.</param>
public sealed class GetVariancesQueryHandler(ReportRunFinder finder, AllocationRunPresenter presenter)
    : IRequestHandler<GetVariancesQuery, VarianceReportDto>
{
    /// <inheritdoc/>
    public Task<VarianceReportDto> Handle(GetVariancesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VarianceReportDto> HandleCoreAsync(GetVariancesQuery request, CancellationToken cancellationToken)
    {
        var run = await finder.FindAsync(request.RunId, request.Year, request.Month, cancellationToken).ConfigureAwait(false);
        var view = await presenter.PresentAsync(run, cancellationToken).ConfigureAwait(false);
        var centers = view.Results!
            .Where(r => string.Equals(r.CostCenter!.Category, CostCenterCategories.ProductionDirect, StringComparison.Ordinal))
            .Select(r =>
            {
                var total = r.PriceVariance + r.EfficiencyVariance + r.VolumeAbsorptionVariance;
                return new CenterVarianceDto
                {
                    CostCenterId = r.CostCenterId,
                    Code = r.CostCenter!.Code,
                    Name = r.CostCenter.Name,
                    ActualHours = r.ActualHours,
                    StandardHoursAllowed = r.StandardHoursAllowed,
                    CapacityNormalHours = r.CapacityNormalHours,
                    ActualHourlyRate = r.ActualHourlyRate,
                    StandardHourlyRate = r.StandardHourlyRate,
                    PriceVariance = r.PriceVariance,
                    EfficiencyVariance = r.EfficiencyVariance,
                    VolumeAbsorptionVariance = r.VolumeAbsorptionVariance,
                    TotalVariance = total,
                    Favorable = total <= 0m,
                };
            })
            .ToList();
        var totals = new VarianceTotalsDto(
            centers.Sum(c => c.PriceVariance), centers.Sum(c => c.EfficiencyVariance), centers.Sum(c => c.VolumeAbsorptionVariance), centers.Sum(c => c.TotalVariance));
        return new VarianceReportDto(run.Id, run.PeriodYear, run.PeriodMonth, run.AccountingStandard, totals, centers);
    }
}
