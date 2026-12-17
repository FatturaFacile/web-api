// <copyright file="GetInspectionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Shows an inspection.</summary>
/// <param name="Id">The inspection.</param>
public sealed record GetInspectionQuery(Guid Id) : IRequest<InspectionDto>;
