// <copyright file="ListTimeEntriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Lists the hours of a project, latest day first.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status filter.</param>
/// <param name="UserId">The person filter.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record ListTimeEntriesQuery(Guid ProjectId, GridRequest Grid, string? Status, Guid? UserId, string? From, string? To) : IQuery<GridResult<TimeEntryDto>>;
