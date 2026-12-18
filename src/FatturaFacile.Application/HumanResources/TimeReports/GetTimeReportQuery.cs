// <copyright file="GetTimeReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Evaluates the working time of a user in a period against the labour law.</summary>
/// <param name="EmployeeId">The user, or null for the current user.</param>
/// <param name="From">The first local day, inclusive.</param>
/// <param name="To">The last local day, inclusive.</param>
public sealed record GetTimeReportQuery(Guid? EmployeeId, DateOnly? From, DateOnly? To) : IRequest<TimeReportDto>;
