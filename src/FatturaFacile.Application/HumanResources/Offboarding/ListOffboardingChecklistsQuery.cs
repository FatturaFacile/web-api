// <copyright file="ListOffboardingChecklistsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Lists the offboarding checklists with their tasks, latest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The employee to list the checklists of, or <see langword="null"/>.</param>
/// <param name="Status">"open" for the checklists with a task left, "completed" for the others, or <see langword="null"/> for all.</param>
public sealed record ListOffboardingChecklistsQuery(GridRequest Grid, Guid? EmployeeId, string? Status) : IRequest<GridResult<OffboardingChecklistDto>>;
