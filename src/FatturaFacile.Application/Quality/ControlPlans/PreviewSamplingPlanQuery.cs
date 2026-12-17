// <copyright file="PreviewSamplingPlanQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Previews the ISO 2859-1 plan of a lot.</summary>
/// <param name="LotSize">The lot size.</param>
/// <param name="Aql">The AQL.</param>
/// <param name="Level">The inspection level.</param>
public sealed record PreviewSamplingPlanQuery(int? LotSize, decimal? Aql, string? Level) : IRequest<SamplingPlanDto>;
