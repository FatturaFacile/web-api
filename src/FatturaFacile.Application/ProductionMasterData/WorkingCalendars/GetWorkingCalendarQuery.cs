// <copyright file="GetWorkingCalendarQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Reads a working calendar.</summary>
/// <param name="Id">The calendar.</param>
public sealed record GetWorkingCalendarQuery(Guid Id) : IQuery<WorkingCalendarDto>;
