// <copyright file="GetTimePresenceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Lists the people who are working or on a break now.</summary>
public sealed record GetTimePresenceQuery : IRequest<IReadOnlyList<TimePresenceDto>>;
