// <copyright file="PreviewSamplingPlanQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using MediatR;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Handles <see cref="PreviewSamplingPlanQuery"/>.</summary>
public sealed class PreviewSamplingPlanQueryHandler : IRequestHandler<PreviewSamplingPlanQuery, SamplingPlanDto>
{
    /// <inheritdoc />
    public Task<SamplingPlanDto> Handle(PreviewSamplingPlanQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var level = request.Level ?? "II";
        var sample = AqlSamplingPlan.Plan(request.LotSize!.Value, request.Aql!.Value, level);
        return Task.FromResult(new SamplingPlanDto(sample.CodeLetter, sample.SampleSize, sample.Accept, sample.Reject, request.Aql.Value, level, request.LotSize.Value, sample.FullInspection));
    }
}
