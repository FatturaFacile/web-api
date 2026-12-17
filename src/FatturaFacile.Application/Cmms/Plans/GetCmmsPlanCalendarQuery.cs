// <copyright file="GetCmmsPlanCalendarQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Reads the schedule between two dates.</summary>
/// <param name="From">The first day; the first of the month when absent.</param>
/// <param name="To">The last day; the end of that month when absent.</param>
public sealed record GetCmmsPlanCalendarQuery(DateOnly? From, DateOnly? To) : IRequest<IReadOnlyList<CmmsCalendarItemDto>>;
