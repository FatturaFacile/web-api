// <copyright file="GetPerDiemQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Gets the calculated per-diem days of a trip with their total, tax-free and taxable amounts.</summary>
/// <param name="TripId">The trip.</param>
public sealed record GetPerDiemQuery(Guid TripId) : IRequest<TravelPerDiemResultDto>;
