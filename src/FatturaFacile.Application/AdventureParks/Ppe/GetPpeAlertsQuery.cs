// <copyright file="GetPpeAlertsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Gets the lifespan and inspection alerts of today.
/// </summary>
public sealed record GetPpeAlertsQuery : IRequest<PpeAlertsDto>;
