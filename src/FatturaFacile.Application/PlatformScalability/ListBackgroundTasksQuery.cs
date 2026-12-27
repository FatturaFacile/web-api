// <copyright file="ListBackgroundTasksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Lists the tasks of the user, newest first.</summary>
/// <param name="Status">The status filter.</param>
/// <param name="Type">The type filter.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="Cursor">The cursor.</param>
public sealed record ListBackgroundTasksQuery(string? Status, string? Type, int? PerPage, string? Cursor) : IRequest<TaskListDto>;
