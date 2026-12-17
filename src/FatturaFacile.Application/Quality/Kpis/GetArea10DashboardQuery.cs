// <copyright file="GetArea10DashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>Gets the quality and maintenance dashboard.</summary>
public sealed record GetArea10DashboardQuery : IRequest<Area10DashboardDto>;
