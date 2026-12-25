// <copyright file="GetIntercompanyNciScheduleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads the non-controlling interests of a run.
/// </summary>
/// <param name="RunId">The consolidation run.</param>
public sealed record GetIntercompanyNciScheduleQuery(Guid RunId) : IRequest<IntercompanyNciScheduleDto>;
