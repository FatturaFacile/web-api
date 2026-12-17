// <copyright file="GetSpcChartQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.ControlPlans;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Analytics;

/// <summary>Handles <see cref="GetSpcChartQuery"/>.</summary>
/// <param name="parameters">The check parameters.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="measurements">The measurements.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetSpcChartQueryHandler(
    IRepository<QualityCheckParameter> parameters,
    IRepository<QualityInspection> inspections,
    IRepository<QualityInspectionMeasurement> measurements,
    IMapper mapper) : IRequestHandler<GetSpcChartQuery, SpcChartDto>
{
    private const int DefaultLimit = 100;

    /// <inheritdoc />
    public Task<SpcChartDto> Handle(GetSpcChartQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Within(DateTime? moment, DateOnly? from, DateOnly? to)
    {
        DateOnly? day = moment is { } value ? DateOnly.FromDateTime(value) : null;
        return (from is null || day >= from) && (to is null || day <= to);
    }

    private async Task<SpcChartDto> HandleCoreAsync(GetSpcChartQuery request, CancellationToken cancellationToken)
    {
        var parameterId = AnalyticsRules.Id(request.ParameterId)!.Value;
        var parameter = await parameters.GetByIdAsync(parameterId, cancellationToken).ConfigureAwait(false) ?? throw InspectionErrors.ParameterNotFound();
        if (!string.Equals(parameter.CheckType, QualityInspectionVocabulary.Quantitative, StringComparison.Ordinal))
        {
            throw InspectionErrors.ParameterNotQuantitative();
        }

        var planId = parameter.ControlPlanId;
        var found = await inspections.ListAsync(i => i.ControlPlanId == planId && i.Status == QualityInspectionVocabulary.Completed, cancellationToken).ConfigureAwait(false);
        var productId = AnalyticsRules.Id(request.ProductId);
        var from = AnalyticsRules.Day(request.From);
        var to = AnalyticsRules.Day(request.To);
        var limit = request.Limit is null ? DefaultLimit : int.Parse(request.Limit, CultureInfo.InvariantCulture);
        var latest = found
            .Where(i => (productId is null || i.ProductId == productId) && Within(i.InspectedAt, from, to))
            .OrderByDescending(i => i.InspectedAt)
            .Take(limit)
            .Reverse()
            .ToList();

        var ids = latest.ConvertAll(i => i.Id);
        var values = (await measurements.ListAsync(m => m.ParameterId == parameterId && ids.Contains(m.InspectionId) && m.MeasuredValue != null, cancellationToken).ConfigureAwait(false))
            .ToLookup(m => m.InspectionId, m => m.MeasuredValue!.Value);
        var chart = XbarRChart.Analyse(
            [.. latest.Select(i => (i.Id, (IReadOnlyList<decimal>)[.. values[i.Id]]))],
            parameter.LowerLimit,
            parameter.UpperLimit);
        var byId = latest.ToDictionary(i => i.Id);
        return new SpcChartDto(
            mapper.Map<ControlPlanParameterDto>(parameter),
            [.. chart.Points.Select(p => new SpcPointDto(p.Key, byId[p.Key].Number, byId[p.Key].LotCode, byId[p.Key].InspectedAt, p.N, p.Mean, p.Range, p.OutOfControl, p.OutOfSpec))],
            chart.CenterLine,
            chart.Ucl,
            chart.Lcl,
            chart.RangeCenter,
            chart.RangeUcl,
            chart.RangeLcl,
            chart.Sigma,
            chart.Mean,
            chart.Cp,
            chart.Cpk,
            chart.OutOfSpecPct,
            chart.SampleCount,
            chart.SubgroupCount);
    }
}
