// <copyright file="GetScheduleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>Gets one step-down schedule with its steps.</summary>
/// <param name="Id">The schedule.</param>
public sealed record GetScheduleQuery(Guid Id) : IQuery<ScheduleDto>;
