// <copyright file="ListAssistantLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Assistant.Dtos;
using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Assistant.Queries;

/// <summary>
/// Query to list assistant question logs in the active tenant (owners and administrators only).
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Outcome">Optional outcome filter.</param>
/// <param name="UserId">Optional user identifier filter (raw string for validation).</param>
/// <param name="From">Optional start date filter (yyyy-MM-dd).</param>
/// <param name="To">Optional end date filter (yyyy-MM-dd).</param>
public sealed record ListAssistantLogsQuery(
    GridRequest Grid,
    string? Outcome,
    string? UserId,
    string? From,
    string? To) : IRequest<GridResult<AssistantLogDto>>;
