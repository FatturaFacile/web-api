// <copyright file="GetGoldenSignalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>The golden signals of the platform.</summary>
/// <param name="WindowMinutes">The window as received, 60 by default.</param>
/// <param name="Points">The steps of the series as received, 30 by default.</param>
public sealed record GetGoldenSignalsQuery(string? WindowMinutes, string? Points) : IRequest<GoldenSignalsDto>;
