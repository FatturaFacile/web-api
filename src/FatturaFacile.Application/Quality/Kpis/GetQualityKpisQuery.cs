// <copyright file="GetQualityKpisQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>Gets the quality indicators.</summary>
public sealed record GetQualityKpisQuery : IRequest<QualityKpisDto>;
