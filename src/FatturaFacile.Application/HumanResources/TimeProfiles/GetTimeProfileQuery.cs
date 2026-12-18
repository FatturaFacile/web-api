// <copyright file="GetTimeProfileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeProfiles;

/// <summary>Reads the time profile of a user; a user without a saved profile has the defaults.</summary>
/// <param name="UserId">The user.</param>
public sealed record GetTimeProfileQuery(Guid UserId) : IRequest<TimeProfileDto>;
