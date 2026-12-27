// <copyright file="GetMetricsExpositionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>The Prometheus exposition of this instance.</summary>
public sealed record GetMetricsExpositionQuery : IRequest<string>;
