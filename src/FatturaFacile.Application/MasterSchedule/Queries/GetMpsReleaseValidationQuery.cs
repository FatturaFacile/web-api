// <copyright file="GetMpsReleaseValidationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>Checks a horizon before its release.</summary>
/// <param name="HorizonId">The horizon.</param>
/// <param name="ScheduleIds">The schedules, all when null or empty.</param>
public sealed record GetMpsReleaseValidationQuery(Guid HorizonId, IReadOnlyList<string>? ScheduleIds) : IRequest<MpsReleaseValidationDto>;
