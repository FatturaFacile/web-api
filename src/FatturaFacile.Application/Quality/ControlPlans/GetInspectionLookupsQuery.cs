// <copyright file="GetInspectionLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Lists the enumerations of the quality inspection records.</summary>
public sealed record GetInspectionLookupsQuery : IRequest<InspectionLookupsDto>;
