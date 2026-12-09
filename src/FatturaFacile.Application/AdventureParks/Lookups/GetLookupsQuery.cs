// <copyright file="GetLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Lookups;

/// <summary>
/// Gets the lookups of the park screens.
/// </summary>
public sealed record GetLookupsQuery : IRequest<LookupsDto>;
